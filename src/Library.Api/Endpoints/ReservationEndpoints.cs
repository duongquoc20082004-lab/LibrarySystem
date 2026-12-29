using Library.Api.Contracts;
using Library.Core.Messaging;
using Library.Core.Models;
using Library.Core.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Library.Api.Endpoints;

public static class ReservationEndpoints
{
    public static IEndpointRouteBuilder MapReservationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/reservations");
        group.MapPost("/", CreateReservation);
        group.MapGet("/", GetReservationsByUser);
        group.MapGet("/{id:guid}", GetReservationById);
        return app;
    }

    // POST /reservations
    // Trả về 202 Accepted: yêu cầu mới chỉ được tiếp nhận. Việc giữ sách
    // (hoặc từ chối khi hết sách) do Reservation Worker xử lý sau, qua RabbitMQ.
    private static async Task<Results<
        Accepted<ReservationResponse>,
        BadRequest<ProblemMessage>,
        NotFound<ProblemMessage>,
        Conflict<ProblemMessage>,
        JsonHttpResult<ProblemMessage>>> CreateReservation(
        CreateReservationRequest request,
        IReservationRepository reservations,
        IBookRepository books,
        IReservationPublisher publisher,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        var logger = loggerFactory.CreateLogger("Reservations");

        if (request.UserId <= 0 || request.BookId <= 0)
        {
            return TypedResults.BadRequest(new ProblemMessage("userId và bookId phải là số nguyên dương"));
        }

        if (!await reservations.UserExistsAsync(request.UserId, cancellationToken))
        {
            logger.LogWarning("Đặt mượn thất bại: không có người dùng {UserId}", request.UserId);
            return TypedResults.NotFound(new ProblemMessage($"Không tìm thấy người dùng có id = {request.UserId}"));
        }

        if (await books.GetByIdAsync(request.BookId, cancellationToken) is null)
        {
            logger.LogWarning("Đặt mượn thất bại: không có sách {BookId}", request.BookId);
            return TypedResults.NotFound(new ProblemMessage($"Không tìm thấy sách có id = {request.BookId}"));
        }

        var reservation = new Reservation { UserId = request.UserId, BookId = request.BookId };

        if (!await reservations.TryAddAsync(reservation, cancellationToken))
        {
            logger.LogWarning("Người dùng {UserId} đã có yêu cầu còn hiệu lực cho sách {BookId}",
                request.UserId, request.BookId);
            return TypedResults.Conflict(new ProblemMessage("Bạn đã có một yêu cầu còn hiệu lực cho cuốn sách này"));
        }

        try
        {
            // Không dùng token của request: yêu cầu đã được lưu, client ngắt kết nối
            // cũng không được bỏ dở việc gửi message.
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await publisher.PublishAsync(new ReservationRequested(reservation.Id), timeout.Token);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Không gửi được yêu cầu {ReservationId} tới RabbitMQ", reservation.Id);

            // Bỏ yêu cầu chưa gửi được, để người dùng đặt lại mà không bị báo trùng.
            if (await reservations.DeleteIfPendingAsync(reservation.Id, CancellationToken.None))
            {
                return TypedResults.Json(
                    new ProblemMessage("Hệ thống đang bận, vui lòng thử lại sau"),
                    statusCode: StatusCodes.Status503ServiceUnavailable);
            }
        }

        logger.LogInformation("Đã nhận yêu cầu {ReservationId}: người dùng {UserId}, sách {BookId}",
            reservation.Id, reservation.UserId, reservation.BookId);

        return TypedResults.Accepted($"/reservations/{reservation.Id}", ReservationResponse.From(reservation));
    }

    // GET /reservations/{id}
    private static async Task<Results<Ok<ReservationResponse>, NotFound<ProblemMessage>>> GetReservationById(
        Guid id, IReservationRepository reservations, CancellationToken cancellationToken)
    {
        var reservation = await reservations.GetByIdAsync(id, cancellationToken);

        return reservation is null
            ? TypedResults.NotFound(new ProblemMessage($"Không tìm thấy yêu cầu có id = {id}"))
            : TypedResults.Ok(ReservationResponse.From(reservation));
    }

    // GET /reservations?userId=1
    private static async Task<Results<Ok<IEnumerable<ReservationResponse>>, NotFound<ProblemMessage>>> GetReservationsByUser(
        int userId, IReservationRepository reservations, CancellationToken cancellationToken)
    {
        if (!await reservations.UserExistsAsync(userId, cancellationToken))
        {
            return TypedResults.NotFound(new ProblemMessage($"Không tìm thấy người dùng có id = {userId}"));
        }

        var result = await reservations.GetByUserAsync(userId, cancellationToken);
        return TypedResults.Ok(result.Select(ReservationResponse.From));
    }
}

using Library.Core.Models;

namespace Library.Api.Contracts;

public record CreateReservationRequest(int UserId, int BookId);

public record ReservationResponse(
    Guid Id, int UserId, int BookId, string Status, string? RejectReason,
    DateTimeOffset CreatedAt, DateTimeOffset? UpdatedAt)
{
    public static ReservationResponse From(Reservation r) =>
        new(r.Id, r.UserId, r.BookId, r.Status.ToString(), r.RejectReason, r.CreatedAt, r.UpdatedAt);
}

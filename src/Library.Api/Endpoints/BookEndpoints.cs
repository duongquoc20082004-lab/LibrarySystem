using Library.Api.Contracts;
using Library.Core.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Library.Api.Endpoints;

public static class BookEndpoints
{
    public static IEndpointRouteBuilder MapBookEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/books");
        group.MapGet("/", GetBooks);
        group.MapGet("/{id:int}", GetBookById);
        return app;
    }

    // GET /books?search=clean
    private static async Task<Ok<IEnumerable<BookSummaryResponse>>> GetBooks(
        string? search, IBookRepository books, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        var result = await books.SearchAsync(search, cancellationToken);
        loggerFactory.CreateLogger("Books")
            .LogInformation("Tra cứu sách, từ khóa '{Search}': {Count} kết quả", search, result.Count);
        return TypedResults.Ok(result.Select(BookSummaryResponse.From));
    }

    // GET /books/{id}
    private static async Task<Results<Ok<BookDetailResponse>, NotFound<ProblemMessage>>> GetBookById(
        int id, IBookRepository books, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        var book = await books.GetByIdAsync(id, cancellationToken);
        if (book is null)
        {
            loggerFactory.CreateLogger("Books").LogWarning("Không tìm thấy sách {BookId}", id);
            return TypedResults.NotFound(new ProblemMessage($"Không tìm thấy sách có id = {id}"));
        }

        return TypedResults.Ok(BookDetailResponse.From(book));
    }
}

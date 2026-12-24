using Library.Core.Models;

namespace Library.Api.Contracts;

public record BookSummaryResponse(int Id, string Title, string Author, int AvailableCopies)
{
    public static BookSummaryResponse From(Book b) => new(b.Id, b.Title, b.Author, b.AvailableCopies);
}

public record BookDetailResponse(
    int Id, string Title, string Author, string Isbn, int TotalCopies, int AvailableCopies)
{
    public static BookDetailResponse From(Book b) =>
        new(b.Id, b.Title, b.Author, b.Isbn, b.TotalCopies, b.AvailableCopies);
}

namespace Library.Core.Models;

public class Book
{
    public int Id { get; init; }
    public required string Title { get; init; }
    public required string Author { get; init; }
    public required string Isbn { get; init; }

    /// <summary>Tổng số bản thư viện sở hữu.</summary>
    public int TotalCopies { get; init; }

    /// <summary>Số bản còn có thể đặt mượn.</summary>
    public int AvailableCopies { get; set; }
}

using Library.Core.Models;
using Library.Core.Repositories;

namespace Library.Api.Data;

/// <summary>
/// Dữ liệu mẫu lưu trong bộ nhớ. Giai đoạn 2 sẽ thay bằng PostgreSQL,
/// các endpoint không phải sửa vì chỉ phụ thuộc vào IBookRepository.
/// </summary>
public class InMemoryBookRepository : IBookRepository
{
    private readonly List<Book> _books =
    [
        new() { Id = 1, Title = "Clean Code", Author = "Robert C. Martin", Isbn = "9780132350884", TotalCopies = 5, AvailableCopies = 5 },
        new() { Id = 2, Title = "Designing Data-Intensive Applications", Author = "Martin Kleppmann", Isbn = "9781449373320", TotalCopies = 3, AvailableCopies = 3 },
        new() { Id = 3, Title = "Distributed Systems", Author = "Maarten van Steen", Isbn = "9781543057386", TotalCopies = 2, AvailableCopies = 2 },
        new() { Id = 4, Title = "Domain-Driven Design", Author = "Eric Evans", Isbn = "9780321125217", TotalCopies = 1, AvailableCopies = 1 },
        new() { Id = 5, Title = "Cấu trúc dữ liệu và giải thuật", Author = "Đỗ Xuân Lôi", Isbn = "SAMPLE-0005", TotalCopies = 4, AvailableCopies = 0 }
    ];

    public Task<IReadOnlyList<Book>> SearchAsync(string? keyword, CancellationToken cancellationToken)
    {
        IEnumerable<Book> query = _books;

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(b =>
                b.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return Task.FromResult<IReadOnlyList<Book>>(query.OrderBy(b => b.Id).ToList());
    }

    public Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        Task.FromResult(_books.FirstOrDefault(b => b.Id == id));
}

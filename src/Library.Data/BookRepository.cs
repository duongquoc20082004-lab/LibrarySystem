using Library.Core.Models;
using Library.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Library.Data;

public class BookRepository(LibraryDbContext db) : IBookRepository
{
    public async Task<IReadOnlyList<Book>> SearchAsync(string? keyword, CancellationToken cancellationToken)
    {
        var query = db.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            // Bỏ ý nghĩa đặc biệt của % và _ trong từ khóa người dùng nhập.
            var escaped = keyword.Trim()
                .Replace("\\", "\\\\")
                .Replace("%", "\\%")
                .Replace("_", "\\_");
            var pattern = $"%{escaped}%";

            query = query.Where(b =>
                EF.Functions.ILike(b.Title, pattern, "\\") ||
                EF.Functions.ILike(b.Author, pattern, "\\"));
        }

        return await query.OrderBy(b => b.Id).ToListAsync(cancellationToken);
    }

    public Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
}

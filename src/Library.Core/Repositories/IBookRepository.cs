using Library.Core.Models;

namespace Library.Core.Repositories;

public interface IBookRepository
{
    Task<IReadOnlyList<Book>> SearchAsync(string? keyword, CancellationToken cancellationToken);
    Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken);
}

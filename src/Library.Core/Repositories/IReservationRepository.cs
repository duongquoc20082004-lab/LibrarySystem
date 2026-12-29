using Library.Core.Models;

namespace Library.Core.Repositories;

public interface IReservationRepository
{
    Task<bool> UserExistsAsync(int userId, CancellationToken cancellationToken);

    /// <summary>
    /// Lưu yêu cầu mới. Trả về false nếu người dùng đã có một yêu cầu
    /// còn hiệu lực cho cùng cuốn sách.
    /// </summary>
    Task<bool> TryAddAsync(Reservation reservation, CancellationToken cancellationToken);

    /// <summary>Xóa yêu cầu nếu vẫn còn Pending. Trả về false nếu nó đã được xử lý.</summary>
    Task<bool> DeleteIfPendingAsync(Guid id, CancellationToken cancellationToken);

    Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Reservation>> GetByUserAsync(int userId, CancellationToken cancellationToken);
}

using Library.Core.Models;

namespace Library.Core.Processing;

public interface IReservationProcessor
{
    /// <summary>
    /// Giữ sách cho một yêu cầu đang Pending. Trả về trạng thái mới, hoặc null nếu
    /// không có gì để làm (yêu cầu không tồn tại hoặc đã được xử lý).
    /// </summary>
    Task<ReservationStatus?> ProcessAsync(Guid reservationId, CancellationToken cancellationToken);
}

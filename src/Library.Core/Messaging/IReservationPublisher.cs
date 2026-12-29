namespace Library.Core.Messaging;

public interface IReservationPublisher
{
    /// <summary>Chỉ hoàn thành khi broker xác nhận đã nhận message; lỗi thì ném ngoại lệ.</summary>
    Task PublishAsync(ReservationRequested message, CancellationToken cancellationToken);
}

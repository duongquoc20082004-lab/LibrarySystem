namespace Library.Core.Models;

// Được sử dụng từ giai đoạn 3.
public class Reservation
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public int UserId { get; init; }
    public int BookId { get; init; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;
    public string? RejectReason { get; set; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
}

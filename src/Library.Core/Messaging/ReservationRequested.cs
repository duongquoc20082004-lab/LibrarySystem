namespace Library.Core.Messaging;

/// <summary>Message API gửi cho Reservation Worker khi có yêu cầu đặt mượn mới.</summary>
public record ReservationRequested(Guid ReservationId);

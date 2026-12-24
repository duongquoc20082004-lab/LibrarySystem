namespace Library.Core.Models;

public enum ReservationStatus
{
    Pending,   // Đã nhận yêu cầu, chờ worker xử lý
    Reserved,  // Đã giữ được một bản sách
    Rejected,  // Bị từ chối (ví dụ: hết sách)
    Borrowed,  // Người dùng đã nhận sách
    Returned   // Đã trả sách
}

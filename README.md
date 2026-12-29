# Hệ thống thư viện và đặt mượn sách phân tán (Đề tài 20)

## Cần cài
- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- Docker Desktop (chạy PostgreSQL và RabbitMQ)
- VS Code, extension **C# Dev Kit** (và **REST Client** để chạy file `.http`)

## Chạy trên VS Code
Mở Docker Desktop và khởi động PostgreSQL, RabbitMQ trước:

```bash
docker compose up -d
```

Bảng và dữ liệu mẫu được tạo tự động khi API chạy lần đầu. Muốn xóa sạch dữ liệu: `docker compose down -v`.

> **Nâng cấp từ giai đoạn 3:** chạy `docker compose down -v` rồi `docker compose up -d` một lần. Các yêu cầu `Pending` tạo ở giai đoạn 3 không có message nên sẽ không bao giờ được xử lý.

1. **File > Open Folder** và chọn thư mục `LibrarySystem` (thư mục chứa README này).
2. Trong tab **Run and Debug**, chọn cấu hình *API + Worker* rồi nhấn **F5**. Trình duyệt mở `http://localhost:5080/books`.

Hoặc chạy bằng terminal:

```bash
dotnet run --project src/Library.Api      # terminal 1
dotnet run --project src/Library.Worker   # terminal 2
```

Trang quản lý RabbitMQ: `http://localhost:15672` (tài khoản `library`, mật khẩu `library_dev`).

Gọi thử API bằng file `src/Library.Api/Library.Api.http`.

## API hiện có
| Phương thức | Đường dẫn | Chức năng |
|---|---|---|
| GET | `/books?search=` | Danh sách, tìm theo tên sách hoặc tác giả |
| GET | `/books/{id}` | Chi tiết và số bản khả dụng |
| POST | `/reservations` | Gửi yêu cầu đặt mượn, trả về `202` và trạng thái `Pending` |
| GET | `/reservations/{id}` | Xem trạng thái một yêu cầu |
| GET | `/reservations?userId=` | Danh sách yêu cầu của một người dùng |

Người dùng mẫu: `1` (Nguyễn Văn An), `2` (Trần Thị Bình).

Mã lỗi khi đặt mượn: `400` dữ liệu không hợp lệ, `404` không có người dùng hoặc sách, `409` đã có yêu cầu còn hiệu lực cho cuốn sách đó.

## Luồng đặt mượn
1. API lưu yêu cầu ở trạng thái `Pending`, gửi message vào queue `reservation.requests` và trả về `202`.
2. Reservation Worker nhận message, trong một transaction: còn sách thì trừ một bản và chuyển `Reserved`, hết sách thì chuyển `Rejected`.
3. Client gọi `GET /reservations/{id}` để xem kết quả.

- Worker tắt: message nằm chờ trong queue, được xử lý khi Worker chạy lại.
- RabbitMQ tắt: API trả `503` và không lưu yêu cầu.
- Message gửi trùng: bị bỏ qua vì yêu cầu không còn `Pending`.

## Cấu trúc
```text
src/Library.Core      Model, interface và message dùng chung
src/Library.Data      EF Core, PostgreSQL, dữ liệu mẫu
src/Library.Messaging Kết nối RabbitMQ, khai báo queue, gửi message
src/Library.Api       Minimal API
src/Library.Worker    Reservation Worker
```

## Lộ trình (mỗi giai đoạn một commit)
- [x] 1. Khung solution, model, tra cứu sách (dữ liệu trong bộ nhớ)
- [x] 2. PostgreSQL, EF Core, dữ liệu mẫu
- [x] 3. API đặt mượn và tra cứu yêu cầu (trạng thái `Pending`)
- [x] 4. RabbitMQ và Reservation Worker (`Reserved` / `Rejected`)
- [ ] 5. Mượn, trả sách; retry, dead-letter queue, xử lý trùng, phục hồi khi lỗi
- [ ] 6. Dockerfile, docker-compose, cấu hình và logging toàn hệ thống
- [ ] 7. Console client, hướng dẫn hoàn chỉnh, báo cáo

## Đưa lên GitHub
Tạo một repository **trống** trên GitHub (không thêm README), rồi chạy:

```bash
git remote add origin https://github.com/<tai-khoan>/<ten-repo>.git
git push -u origin main
```

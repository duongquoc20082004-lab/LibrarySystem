using Library.Core.Models;
using Library.Core.Processing;
using Microsoft.EntityFrameworkCore;

namespace Library.Data;

public class ReservationProcessor(LibraryDbContext db) : IReservationProcessor
{
    public Task<ReservationStatus?> ProcessAsync(Guid reservationId, CancellationToken cancellationToken)
    {
        // EnableRetryOnFailure yêu cầu cả transaction nằm trong execution strategy.
        var strategy = db.Database.CreateExecutionStrategy();

        return strategy.ExecuteAsync(async token =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(token);
            var now = DateTimeOffset.UtcNow;

            // Bước 1: "giành" yêu cầu. Chỉ dòng còn Pending mới được cập nhật và bị khóa
            // đến khi commit, nên message gửi trùng không trừ sách hai lần.
            var claimed = await db.Reservations
                .Where(r => r.Id == reservationId && r.Status == ReservationStatus.Pending)
                .ExecuteUpdateAsync(set => set
                    .SetProperty(r => r.Status, ReservationStatus.Reserved)
                    .SetProperty(r => r.UpdatedAt, now), token);

            if (claimed == 0)
            {
                return (ReservationStatus?)null;
            }

            // Bước 2: trừ một bản bằng một câu UPDATE có điều kiện, để nhiều worker
            // chạy song song cũng không thể giữ quá số sách đang có.
            var taken = await db.Books
                .Where(b => db.Reservations.Any(r => r.Id == reservationId && r.BookId == b.Id)
                            && b.AvailableCopies > 0)
                .ExecuteUpdateAsync(set => set
                    .SetProperty(b => b.AvailableCopies, b => b.AvailableCopies - 1), token);

            var result = ReservationStatus.Reserved;

            if (taken == 0)
            {
                result = ReservationStatus.Rejected;
                await db.Reservations
                    .Where(r => r.Id == reservationId)
                    .ExecuteUpdateAsync(set => set
                        .SetProperty(r => r.Status, ReservationStatus.Rejected)
                        .SetProperty(r => r.RejectReason, "Sách đã hết bản khả dụng"), token);
            }

            await transaction.CommitAsync(token);
            return result;
        }, cancellationToken);
    }
}

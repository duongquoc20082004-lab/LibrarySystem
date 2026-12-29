using Library.Core.Models;
using Library.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Library.Data;

public class ReservationRepository(LibraryDbContext db) : IReservationRepository
{
    public Task<bool> UserExistsAsync(int userId, CancellationToken cancellationToken) =>
        db.Users.AnyAsync(u => u.Id == userId, cancellationToken);

    public async Task<bool> TryAddAsync(Reservation reservation, CancellationToken cancellationToken)
    {
        db.Reservations.Add(reservation);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: LibraryDbContext.ActiveReservationIndex
        })
        {
            db.Entry(reservation).State = EntityState.Detached;
            return false;
        }
    }

    public async Task<bool> DeleteIfPendingAsync(Guid id, CancellationToken cancellationToken) =>
        await db.Reservations
            .Where(r => r.Id == id && r.Status == ReservationStatus.Pending)
            .ExecuteDeleteAsync(cancellationToken) > 0;

    public Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        db.Reservations.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Reservation>> GetByUserAsync(int userId, CancellationToken cancellationToken) =>
        await db.Reservations.AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
}

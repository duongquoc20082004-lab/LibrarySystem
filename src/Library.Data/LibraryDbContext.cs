using Library.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Data;

public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public const string ActiveReservationIndex = "IX_Reservations_Active_User_Book";

    public DbSet<Book> Books => Set<Book>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>(book =>
        {
            book.Property(b => b.Id).ValueGeneratedNever();
            book.Property(b => b.Title).HasMaxLength(200);
            book.Property(b => b.Author).HasMaxLength(100);
            book.Property(b => b.Isbn).HasMaxLength(20);
            book.HasIndex(b => b.Isbn).IsUnique();

            // Database tự chặn việc số bản khả dụng âm hoặc vượt tổng số bản.
            book.ToTable(t => t.HasCheckConstraint(
                "CK_Books_AvailableCopies",
                "\"AvailableCopies\" >= 0 AND \"AvailableCopies\" <= \"TotalCopies\""));
        });

        modelBuilder.Entity<User>(user =>
        {
            user.Property(u => u.Id).ValueGeneratedNever();
            user.Property(u => u.FullName).HasMaxLength(100);
            user.Property(u => u.Email).HasMaxLength(200);
            user.HasIndex(u => u.Email).IsUnique();
        });

        modelBuilder.Entity<Reservation>(reservation =>
        {
            reservation.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
            reservation.Property(r => r.RejectReason).HasMaxLength(500);
            reservation.HasOne<User>().WithMany().HasForeignKey(r => r.UserId);
            reservation.HasOne<Book>().WithMany().HasForeignKey(r => r.BookId);

            // Mỗi người chỉ có tối đa một yêu cầu còn hiệu lực cho một cuốn sách,
            // kể cả khi hai request đến cùng lúc.
            reservation.HasIndex(r => new { r.UserId, r.BookId }, ActiveReservationIndex)
                .IsUnique()
                .HasFilter("\"Status\" IN ('Pending', 'Reserved', 'Borrowed')");
        });

        SeedData.Apply(modelBuilder);
    }
}

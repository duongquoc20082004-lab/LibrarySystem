using Library.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.Data;

/// <summary>Dữ liệu mẫu, được ghi vào database khi tạo bảng lần đầu.</summary>
internal static class SeedData
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Clean Code", Author = "Robert C. Martin", Isbn = "9780132350884", TotalCopies = 5, AvailableCopies = 5 },
            new Book { Id = 2, Title = "Designing Data-Intensive Applications", Author = "Martin Kleppmann", Isbn = "9781449373320", TotalCopies = 3, AvailableCopies = 3 },
            new Book { Id = 3, Title = "Distributed Systems", Author = "Maarten van Steen", Isbn = "9781543057386", TotalCopies = 2, AvailableCopies = 2 },
            new Book { Id = 4, Title = "Domain-Driven Design", Author = "Eric Evans", Isbn = "9780321125217", TotalCopies = 1, AvailableCopies = 1 },
            new Book { Id = 5, Title = "Cấu trúc dữ liệu và giải thuật", Author = "Đỗ Xuân Lôi", Isbn = "SAMPLE-0005", TotalCopies = 4, AvailableCopies = 0 });

        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, FullName = "Nguyễn Văn An", Email = "an@example.com" },
            new User { Id = 2, FullName = "Trần Thị Bình", Email = "binh@example.com" });
    }
}

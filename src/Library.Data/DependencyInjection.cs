using Library.Core.Processing;
using Library.Core.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Library.Data;

public static class DependencyInjection
{
    public static IServiceCollection AddLibraryData(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<LibraryDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql.EnableRetryOnFailure()));
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IReservationProcessor, ReservationProcessor>();
        return services;
    }

    /// <summary>
    /// Tạo bảng và dữ liệu mẫu nếu chưa có. Thử lại nhiều lần vì
    /// PostgreSQL có thể khởi động chậm hơn ứng dụng.
    /// </summary>
    public static async Task InitializeLibraryDatabaseAsync(this IServiceProvider services, ILogger logger)
    {
        const int maxAttempts = 10;

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await using var scope = services.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
                await db.Database.EnsureCreatedAsync();
                logger.LogInformation("Database đã sẵn sàng");
                return;
            }
            catch (Exception ex) when (attempt < maxAttempts)
            {
                logger.LogWarning("Chưa kết nối được database (lần {Attempt}/{Max}): {Error}",
                    attempt, maxAttempts, ex.Message);
                await Task.Delay(TimeSpan.FromSeconds(3));
            }
        }
    }
}

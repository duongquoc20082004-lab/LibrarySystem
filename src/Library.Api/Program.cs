using Library.Api.Endpoints;
using Library.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Library")
    ?? throw new InvalidOperationException("Thiếu cấu hình ConnectionStrings:Library");

builder.Services.AddLibraryData(connectionString);

var app = builder.Build();

await app.Services.InitializeLibraryDatabaseAsync(app.Logger);

app.MapGet("/", () => "Library API đang chạy. Thử GET /books");
app.MapBookEndpoints();
app.MapReservationEndpoints();

app.Run();

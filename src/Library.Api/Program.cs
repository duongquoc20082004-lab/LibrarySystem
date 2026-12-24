using Library.Api.Data;
using Library.Api.Endpoints;
using Library.Core.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IBookRepository, InMemoryBookRepository>();

var app = builder.Build();

app.MapGet("/", () => "Library API đang chạy. Thử GET /books");
app.MapBookEndpoints();

app.Run();

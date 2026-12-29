using Library.Data;
using Library.Messaging;
using Library.Worker;

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Library")
    ?? throw new InvalidOperationException("Thiếu cấu hình ConnectionStrings:Library");

builder.Services.AddLibraryData(connectionString);
builder.Services.AddSingleton(RabbitMqOptions.From(builder.Configuration));
builder.Services.AddHostedService<ReservationWorker>();

builder.Build().Run();

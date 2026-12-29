using System.Text.Json;
using Library.Core.Messaging;
using Library.Core.Processing;
using Library.Messaging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Library.Worker;

/// <summary>Nhận yêu cầu đặt mượn từ RabbitMQ và giữ sách.</summary>
public class ReservationWorker(
    RabbitMqOptions options,
    IServiceScopeFactory scopeFactory,
    ILogger<ReservationWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var connection = await ConnectAsync(stoppingToken);
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await ReservationQueue.DeclareAsync(channel, stoppingToken);
        // Mỗi worker chỉ nhận một message chưa xác nhận tại một thời điểm.
        await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += (_, delivery) => HandleAsync(channel, delivery, stoppingToken);

        await channel.BasicConsumeAsync(ReservationQueue.Name, autoAck: false, consumer, stoppingToken);
        logger.LogInformation("Đang chờ yêu cầu trên queue {Queue}", ReservationQueue.Name);

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    // RabbitMQ có thể khởi động chậm hơn worker, nên thử lại cho đến khi được.
    private async Task<IConnection> ConnectAsync(CancellationToken stoppingToken)
    {
        var factory = options.CreateConnectionFactory("reservation-worker");

        while (true)
        {
            try
            {
                return await factory.CreateConnectionAsync(stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning("Chưa kết nối được RabbitMQ: {Error}. Thử lại sau 3 giây", ex.Message);
                await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
            }
        }
    }

    private async Task HandleAsync(IChannel channel, BasicDeliverEventArgs delivery, CancellationToken stoppingToken)
    {
        // Đọc body ngay: vùng nhớ này chỉ hợp lệ trong lúc xử lý sự kiện.
        ReservationRequested? message;
        try
        {
            message = JsonSerializer.Deserialize<ReservationRequested>(delivery.Body.Span);
        }
        catch (JsonException)
        {
            message = null;
        }

        if (message is null || message.ReservationId == Guid.Empty)
        {
            logger.LogError("Bỏ message không đúng định dạng");
            await channel.BasicRejectAsync(delivery.DeliveryTag, requeue: false, stoppingToken);
            return;
        }

        try
        {
            await using var scope = scopeFactory.CreateAsyncScope();
            var processor = scope.ServiceProvider.GetRequiredService<IReservationProcessor>();
            var status = await processor.ProcessAsync(message.ReservationId, stoppingToken);

            if (status is null)
            {
                logger.LogWarning("Bỏ qua yêu cầu {ReservationId}: không còn Pending", message.ReservationId);
            }
            else
            {
                logger.LogInformation("Yêu cầu {ReservationId} -> {Status}", message.ReservationId, status);
            }

            // Chỉ xác nhận sau khi database đã commit.
            await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, stoppingToken);
        }
        catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
        {
            logger.LogError(ex, "Lỗi khi xử lý yêu cầu {ReservationId}, trả lại queue", message.ReservationId);
            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            await channel.BasicNackAsync(delivery.DeliveryTag, multiple: false, requeue: true, stoppingToken);
        }
    }
}

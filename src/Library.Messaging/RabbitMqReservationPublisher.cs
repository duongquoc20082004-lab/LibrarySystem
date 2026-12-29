using System.Text.Json;
using Library.Core.Messaging;
using RabbitMQ.Client;

namespace Library.Messaging;

/// <summary>
/// Gửi message với publisher confirm. Kết nối được mở ở lần gửi đầu tiên,
/// nên API vẫn khởi động được khi RabbitMQ chưa sẵn sàng.
/// </summary>
public sealed class RabbitMqReservationPublisher(RabbitMqOptions options) : IReservationPublisher, IAsyncDisposable
{
    // IChannel không an toàn khi nhiều request dùng cùng lúc.
    private readonly SemaphoreSlim _lock = new(1, 1);
    private IConnection? _connection;
    private IChannel? _channel;

    public async Task PublishAsync(ReservationRequested message, CancellationToken cancellationToken)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            var channel = await GetChannelAsync(cancellationToken);
            var properties = new BasicProperties
            {
                Persistent = true,
                ContentType = "application/json",
                MessageId = message.ReservationId.ToString()
            };

            // Ném ngoại lệ nếu broker từ chối hoặc không định tuyến được.
            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: ReservationQueue.Name,
                mandatory: true,
                basicProperties: properties,
                body: JsonSerializer.SerializeToUtf8Bytes(message),
                cancellationToken: cancellationToken);
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<IChannel> GetChannelAsync(CancellationToken cancellationToken)
    {
        if (_channel is { IsOpen: true })
        {
            return _channel;
        }

        if (_channel is not null)
        {
            await _channel.DisposeAsync();
            _channel = null;
        }

        if (_connection is not { IsOpen: true })
        {
            if (_connection is not null)
            {
                await _connection.DisposeAsync();
                _connection = null;
            }

            _connection = await options.CreateConnectionFactory("library-api")
                .CreateConnectionAsync(cancellationToken);
        }

        var channel = await _connection.CreateChannelAsync(
            new CreateChannelOptions(
                publisherConfirmationsEnabled: true,
                publisherConfirmationTrackingEnabled: true),
            cancellationToken);
        await ReservationQueue.DeclareAsync(channel, cancellationToken);

        return _channel = channel;
    }

    public async ValueTask DisposeAsync()
    {
        if (_channel is not null) await _channel.DisposeAsync();
        if (_connection is not null) await _connection.DisposeAsync();
        _lock.Dispose();
    }
}

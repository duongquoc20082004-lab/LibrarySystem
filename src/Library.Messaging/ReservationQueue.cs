using RabbitMQ.Client;

namespace Library.Messaging;

public static class ReservationQueue
{
    public const string Name = "reservation.requests";

    /// <summary>
    /// API và Worker cùng khai báo queue, nên bên nào chạy trước cũng được.
    /// Queue durable để không mất khi RabbitMQ khởi động lại.
    /// </summary>
    public static Task DeclareAsync(IChannel channel, CancellationToken cancellationToken) =>
        channel.QueueDeclareAsync(Name, durable: true, exclusive: false, autoDelete: false,
            cancellationToken: cancellationToken);
}

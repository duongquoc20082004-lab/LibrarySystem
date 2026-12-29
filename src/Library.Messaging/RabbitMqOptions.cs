using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

namespace Library.Messaging;

/// <summary>Cấu hình kết nối, đọc từ mục "RabbitMq" trong appsettings.</summary>
public class RabbitMqOptions
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";

    public static RabbitMqOptions From(IConfiguration configuration) =>
        configuration.GetSection("RabbitMq").Get<RabbitMqOptions>() ?? new RabbitMqOptions();

    public ConnectionFactory CreateConnectionFactory(string clientName) => new()
    {
        HostName = Host,
        Port = Port,
        UserName = UserName,
        Password = Password,
        ClientProvidedName = clientName
    };
}

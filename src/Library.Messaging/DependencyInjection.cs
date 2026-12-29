using Library.Core.Messaging;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Messaging;

public static class DependencyInjection
{
    public static IServiceCollection AddReservationPublisher(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(RabbitMqOptions.From(configuration));
        services.AddSingleton<IReservationPublisher, RabbitMqReservationPublisher>();
        return services;
    }
}

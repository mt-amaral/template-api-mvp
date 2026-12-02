using Api.Messaging;
using Api.Messaging.Abstractions;
using Api.Messaging.Outbox;
using Api.Messaging.Publishers;

namespace Api.Configurations.Setup;

public static class MessagingSetup
{
    public static IServiceCollection AddMessagingSetup(this IServiceCollection services)
    {
        services.AddSingleton<RabbitMqConnection>();
        services.AddSingleton<IEventPublisher, RabbitMqEventPublisher>();
        services.AddScoped<IOutbox, OutboxWriter>();
        services.AddHostedService<OutboxPublisher>();

        return services;
    }
}

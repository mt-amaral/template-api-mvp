using Api.Configurations;
using Api.Messaging.Abstractions;
using Api.Messaging.Exceptions;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

namespace Api.Messaging.Publishers;

public class RabbitMqEventPublisher(RabbitMqConnection connection, ILogger<RabbitMqEventPublisher> logger) : IEventPublisher
{
    public async Task PublishAsync(string queue, Guid messageId, ReadOnlyMemory<byte> body, CancellationToken ct)
    {
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(ConfigApp.OutboxPublishTimeoutSeconds));

        var channelOptions = new CreateChannelOptions(
            publisherConfirmationsEnabled: true,
            publisherConfirmationTrackingEnabled: true);

        await using var channel = await connection.CreateChannelAsync(channelOptions, timeoutCts.Token);

        var properties = new BasicProperties
        {
            Persistent = true,
            ContentType = "application/json",
            MessageId = messageId.ToString()
        };

        try
        {
            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: queue,
                mandatory: true,
                basicProperties: properties,
                body: body,
                cancellationToken: timeoutCts.Token);
        }
        catch (PublishReturnException ex)
        {
            throw new UnroutableMessageException(queue, messageId, ex);
        }

        logger.LogInformation("Mensagem {MessageId} publicada na fila {Queue}", messageId, queue);
    }
}

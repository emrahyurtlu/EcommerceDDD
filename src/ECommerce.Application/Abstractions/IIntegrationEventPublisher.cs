namespace ECommerce.Application.Abstractions;
public interface IIntegrationEventPublisher
{
    /// <summary>
    /// Publishes the given JSON payload to the specified topic.
    /// </summary>
    Task PublishAsync(string topic, string payloadJson, CancellationToken ct);
}
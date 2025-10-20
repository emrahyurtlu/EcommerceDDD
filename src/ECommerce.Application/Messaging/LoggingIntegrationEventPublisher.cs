using ECommerce.Application.Abstractions;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Messaging;

public sealed class LoggingIntegrationEventPublisher : IIntegrationEventPublisher
{
    private readonly ILogger<LoggingIntegrationEventPublisher> _logger;
    public LoggingIntegrationEventPublisher(ILogger<LoggingIntegrationEventPublisher> logger) => _logger = logger;

    public Task PublishAsync(string topic, string payloadJson, CancellationToken ct)
    {
        _logger.LogInformation("IntegrationEvent PUBLISH → {Topic} | {Payload}", topic, payloadJson);
        return Task.CompletedTask;
    }
}

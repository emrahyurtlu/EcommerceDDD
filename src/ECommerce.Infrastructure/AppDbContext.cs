using Ecommerce.Domain.Abstractions;
using ECommerce.Application.Abstractions;
using ECommerce.Domain.DomainEvents;
using ECommerce.Infrastructure.Outbox;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Reflection;
using System.Text.Json;

namespace ECommerce.Infrastructure;

/// <summary>
/// EF Core DbContext that also acts as UnitOfWork and publishes Domain Events after successful persist.
/// </summary>
public sealed class AppDbContext : DbContext, IUnitOfWork
{
    private readonly IMediator _mediator;

    public AppDbContext(DbContextOptions<AppDbContext> options, IMediator mediator) : base(options)
        => _mediator = mediator;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Apply all IEntityTypeConfiguration<T> from this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        // 1) Collect domain events
        var domainEntities = ChangeTracker.Entries<Entity<Guid>>()
            .Where(e => e.Entity.DomainEvents.Any())
            .Select(e => e.Entity)
            .ToList();

        var domainEvents = domainEntities.SelectMany(e => e.DomainEvents).ToList();

        // 2) Map to outbox rows
        if (domainEvents.Count > 0)
        {
            var corr = Activity.Current?.TraceId.ToString();
            Guid? correlationId = Guid.TryParse(corr, out var g) ? g : null;
            var traceId = Activity.Current?.Id;

            var outbox = new List<OutboxMessage>(domainEvents.Count);
            foreach (var de in domainEvents)
            {
                var (topic, type, payload) = MapToIntegrationMessage(de);
                outbox.Add(new OutboxMessage
                {
                    Topic = topic,
                    Type = type,
                    Payload = JsonSerializer.Serialize(payload),
                    Status = OutboxStatus.Pending,          // 0
                    AttemptCount = 0,
                    OccurredOnUtc = DateTime.UtcNow,
                    CorrelationId = correlationId,
                    TraceId = traceId
                });
            }
            Set<OutboxMessage>().AddRange(outbox);
        }

        // 3) Persist aggregate changes + outbox atomically
        var result = await base.SaveChangesAsync(ct);

        // 4) Optionally: still publish in-process handlers (synchronous, same process)
        foreach (var de in domainEvents)
            await _mediator.Publish(de, ct);

        // 5) Clear domain events
        domainEntities.ForEach(e => e.ClearDomainEvents());

        return result;
    }

    private static (string topic, string type, object payload) MapToIntegrationMessage(object domainEvent)
    {
        switch (domainEvent)
        {
            case DomainEvents.OrderPaid ev:
                return ("orders.paid", nameof(DomainEvents.OrderPaid), new
                {
                    orderId = ev.OrderId,
                    customerId = ev.CustomerId,
                    occurredOnUtc = DateTime.UtcNow
                });

            case DomainEvents.OrderShipped ev:
                return ("orders.shipped", nameof(DomainEvents.OrderShipped), new
                {
                    orderId = ev.OrderId,
                    occurredOnUtc = DateTime.UtcNow
                });

            case DomainEvents.CustomerCreated ev:
                return ("customers.created", nameof(DomainEvents.CustomerCreated), new
                {
                    customerId = ev.CustomerId,
                    occurredOnUtc = DateTime.UtcNow
                });

            // Add mappings for other events as needed
            default:
                return ("domain.unknown", domainEvent.GetType().Name, domainEvent);
        }
    }
}


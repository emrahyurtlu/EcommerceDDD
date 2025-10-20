namespace ECommerce.Infrastructure.Outbox;

/// <summary>
/// Persisted integration message to guarantee reliable delivery.
/// </summary>
public sealed class OutboxMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // Routing / type info
    public string Topic { get; set; } = default!;        // e.g. "orders.paid"
    public string Type { get; set; } = default!;         // e.g. "OrderPaid"
    public string Payload { get; set; } = default!;      // JSON (already serialized)

    // Tracking
    public OutboxStatus Status { get; set; } = OutboxStatus.Pending; // 0..3
    public int AttemptCount { get; set; } = 0;
    public DateTime OccurredOnUtc { get; set; } = DateTime.UtcNow;
    public DateTime? LockedUntilUtc { get; set; }
    public string? LockOwner { get; set; }
    public DateTime? ProcessedOnUtc { get; set; }
    public string? Error { get; set; }

    // Correlation (optional but recommended)
    public Guid? CorrelationId { get; set; }
    public string? TraceId { get; set; }
}

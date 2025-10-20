namespace ECommerce.Infrastructure.Outbox;

/// <summary>
/// 0: Pending, 1: Processing, 2: Completed, 3: Failed
/// </summary>
public enum OutboxStatus
{
    Pending = 0,
    Processing = 1,
    Completed = 2,
    Failed = 3
}

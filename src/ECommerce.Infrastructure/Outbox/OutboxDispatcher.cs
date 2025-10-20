using ECommerce.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ECommerce.Infrastructure.Outbox;

public sealed class OutboxDispatcher : BackgroundService
{
    private readonly IServiceProvider _sp;
    private readonly ILogger<OutboxDispatcher> _logger;

    // Tuning knobs
    private const int BatchSize = 50;
    private static readonly TimeSpan PollDelay = TimeSpan.FromSeconds(2);
    private static readonly TimeSpan LockLease = TimeSpan.FromSeconds(30);
    private const int MaxAttemptsBeforeDead = 1000; // leave high; your retry policy will inspect status==Failed

    public OutboxDispatcher(IServiceProvider sp, ILogger<OutboxDispatcher> logger)
    {
        _sp = sp; _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // small delay so app fully boots
        await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);

        var workerId = $"outbox-{Environment.MachineName}-{Guid.NewGuid():N}".ToLowerInvariant();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var pub = scope.ServiceProvider.GetRequiredService<IIntegrationEventPublisher>();

                // 1) Acquire a batch: Pending (0) not locked or lease expired
                var now = DateTime.UtcNow;
                var batch = await db.Set<OutboxMessage>()
                    .Where(x => x.Status == OutboxStatus.Pending &&
                                (x.LockedUntilUtc == null || x.LockedUntilUtc < now) &&
                                x.AttemptCount < MaxAttemptsBeforeDead)
                    .OrderBy(x => x.OccurredOnUtc)
                    .Take(BatchSize)
                    .ToListAsync(stoppingToken);

                if (batch.Count == 0)
                {
                    await Task.Delay(PollDelay, stoppingToken);
                    continue;
                }

                // 2) Mark as Processing (1) with lease
                foreach (var m in batch)
                {
                    m.Status = OutboxStatus.Processing;
                    m.LockedUntilUtc = now.Add(LockLease);
                    m.LockOwner = workerId;
                    m.Error = null;
                }
                await db.SaveChangesAsync(stoppingToken);

                // 3) Publish each
                foreach (var msg in batch)
                {
                    try
                    {
                        await pub.PublishAsync(msg.Topic, msg.Payload, stoppingToken);

                        // success → Completed (2)
                        msg.Status = OutboxStatus.Completed;
                        msg.ProcessedOnUtc = DateTime.UtcNow;
                        msg.LockedUntilUtc = null;
                        msg.LockOwner = null;
                        msg.Error = null;
                    }
                    catch (OperationCanceledException) { throw; } // let host stop gracefully
                    catch (Exception ex)
                    {
                        // failure → Failed (3), increase attempts, keep for retry policy
                        msg.Status = OutboxStatus.Failed;
                        msg.AttemptCount++;
                        msg.Error = ex.Message;
                        // Optional: backoff by pushing lock into future
                        msg.LockedUntilUtc = DateTime.UtcNow.AddSeconds(Math.Min(60, Math.Pow(2, Math.Clamp(msg.AttemptCount, 0, 8))));
                        msg.LockOwner = null;

                        _logger.LogError(ex, "Outbox publish failed: {Id} ({Topic}), attempt={Attempt}", msg.Id, msg.Topic, msg.AttemptCount);
                    }
                }

                await db.SaveChangesAsync(stoppingToken);
            }
            catch (OperationCanceledException) { /* normal shutdown */ }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Outbox dispatcher loop error");
                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }
    }
}


using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.Infra.Persistence.DbContext.Helper;

namespace Shared.Infra.Messaging;

public sealed record OutboxLease(string LeaseId, DateTimeOffset LockedUntil, IReadOnlyList<OutboxMessage> Messages);
public interface IOutboxStore
{
    Task<OutboxLease?> ClaimAsync(int batchSize, string workerId, TimeSpan leaseDuration, CancellationToken ct);
    Task<bool> MarkPublishedAsync(Guid outboxId, string leaseId, DateTimeOffset now, CancellationToken cancellationToken);

    Task<bool> MarkFailedAsync(Guid outboxId, string leaseId, GlobalRetryDecision decision, CancellationToken cancellationToken);

    Task<bool> MarkDeadLetterAsync(Guid outboxId, string leaseId, GlobalRetryDecision decision, CancellationToken cancellationToken);
}

public sealed class OutboxStore(IAppDbContext db, ITimeZoneService timeService, ILogger<OutboxStore> logger) : IOutboxStore
{
    public async Task<OutboxLease?> ClaimAsync(int batchSize, string workerId, TimeSpan leaseDuration, CancellationToken cancellationToken)
    {
        var now = timeService.UtcNow;

        var leaseId = workerId;
        var lockedUntil = now.Add(leaseDuration);
        logger.LogDebug("Claiming up to {BatchSize} outbox messages for worker {WorkerId} with lease duration {LeaseDuration}.", batchSize, workerId, leaseDuration);
        return await db.ExecuteStrategyAsync(
            async ct =>
            {
                var messages = await db.Set<OutboxMessage>()
                    .FromSqlInterpolated($"""
                        SELECT *
                        FROM enricher."OutboxMessages"
                        WHERE
                            "Status" IN ({(int)OutboxStatus.None}, {(int)OutboxStatus.Failed})
                            AND "PublishedAt" IS NULL
                            AND
                            (
                                "NextAttemptAt" IS NULL
                                OR "NextAttemptAt" <= {now}
                            )
                            AND
                            (
                                "LockedUntil" IS NULL
                                OR "LockedUntil" <= {now}
                            )
                        ORDER BY "CreatedDate"
                        FOR UPDATE SKIP LOCKED
                        LIMIT {batchSize}
                        """)
                    .IgnoreQueryFilters()
                    .AsTracking()
                    .ToListAsync(ct);

                if (messages.Count == 0)
                {
                    return null;
                }

                foreach (var message in messages)
                {
                    message.AcquireLease(leaseId, lockedUntil);
                }

                await db.SaveChangesAsync(ct);

                return new OutboxLease(leaseId, lockedUntil, messages);
            },
        cancellationToken);
    }

    public async Task<bool> MarkPublishedAsync(Guid outboxId, string leaseId, DateTimeOffset now, CancellationToken ct)
    {
        var affected = await db.Set<OutboxMessage>()
                .Where(x =>
                    x.Id == outboxId &&
                    x.LeaseId == leaseId &&
                    x.LockedUntil > now &&
                    x.PublishedAt == null
                )
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(x => x.Status, OutboxStatus.Published)
                        .SetProperty(x => x.PublishedAt, now)
                        .SetProperty(x => x.NextAttemptAt, (DateTimeOffset?)null)
                        .SetProperty(x => x.LastError, (string?)null)
                        .SetProperty(x => x.LeaseId, (string?)null)
                        .SetProperty(x => x.LockedUntil, (DateTimeOffset?)null),
                    ct);

        return affected == 1;
    }

    public async Task<bool> MarkFailedAsync(Guid outboxId, string leaseId, GlobalRetryDecision decision, CancellationToken ct)
    {
        var affected = await db.Set<OutboxMessage>()
                .Where(x =>
                    x.Id == outboxId &&
                    x.LeaseId == leaseId &&
                    x.PublishedAt == null
                )
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(x => x.Status, OutboxStatus.Failed)
                        .SetProperty(x => x.AttemptCount, x => x.AttemptCount + 1)
                        .SetProperty(x => x.NextAttemptAt, decision.NextAttemptAt)
                        .SetProperty(x => x.LastError, decision.Reason)
                        .SetProperty(x => x.LeaseId, (string?)null)
                        .SetProperty(x => x.LockedUntil, (DateTimeOffset?)null),
                    ct);

        return affected == 1;
    }

    public async Task<bool> MarkDeadLetterAsync(Guid outboxId, string leaseId, GlobalRetryDecision decision, CancellationToken ct)
    {
        var affected = await db.Set<OutboxMessage>()
                .Where(x =>
                    x.Id == outboxId &&
                    x.LeaseId == leaseId &&
                    x.PublishedAt == null
                )
                .ExecuteUpdateAsync(
                    setters => setters
                        .SetProperty(x => x.Status, OutboxStatus.DeadLetter)
                        .SetProperty(x => x.AttemptCount, x => x.AttemptCount + 1)
                        .SetProperty(x => x.NextAttemptAt, (DateTimeOffset?)null)
                        .SetProperty(x => x.LastError, decision.Reason)
                        .SetProperty(x => x.LeaseId, (string?)null)
                        .SetProperty(x => x.LockedUntil, (DateTimeOffset?)null),
                    ct);

        if (affected == 1)
        {
            logger.LogError("Outbox {OutboxId} moved to DeadLetter. " + "LeaseId={LeaseId}", outboxId, leaseId);
            return true;
        }

        logger.LogWarning("Unable to dead-letter outbox {OutboxId}. " + "LeaseId={LeaseId} may have expired.", outboxId, leaseId);
        return false;
    }
}
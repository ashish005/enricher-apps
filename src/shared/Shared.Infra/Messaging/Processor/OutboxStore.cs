using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;

namespace Shared.Infra.Messaging;

/// <summary>
/// Producer-side outbox persistence. All row state transitions are conditional
/// ExecuteUpdates fenced on the caller's lease id, so a worker that lost its lease
/// (expired mid-processing, reclaimed by another replica) can never overwrite the
/// new owner's claim. Claiming is a SELECT ... FOR UPDATE SKIP LOCKED inside one
/// transaction: contenders skip rows locked by another replica's claim instead of
/// colliding on them, and only rows still unclaimed at update time get leased —
/// safe for any number of concurrent worker replicas.
/// </summary>
public interface IOutboxStore
{
    /// <summary>
    /// Claims up to <paramref name="batchSize"/> due rows under <paramref name="leaseId"/>.
    /// Returns the ids actually leased.
    /// </summary>
    Task<IReadOnlyList<Guid>> TryClaimBatchAsync(
        int batchSize, string leaseId, TimeSpan leaseDuration, DateTimeOffset now, CancellationToken ct);

    /// <summary>Marks the row published. Returns false when the lease is no longer held.</summary>
    Task<bool> CompleteAsync(Guid id, string leaseId, DateTimeOffset processedAt, CancellationToken ct);

    /// <summary>
    /// Records a failure outcome computed by the caller (status, retry count,
    /// next-retry time). Returns false when the lease is no longer held.
    /// </summary>
    Task<bool> FailAsync(
        Guid id, string leaseId, OutboxStatus status, int retryCount, string error,
        DateTimeOffset? nextRetryAt, CancellationToken ct);

    /// <summary>Releases the lease so the row is immediately reclaimable.</summary>
    Task ReleaseAsync(Guid id, string leaseId, CancellationToken ct);

    /// <summary>Extends LockedUntil. Returns false when the lease is no longer held.</summary>
    Task<bool> RenewLeaseAsync(Guid id, string leaseId, DateTimeOffset lockedUntil, CancellationToken ct);
}

public sealed class OutboxStore(IAppDbContext db) : IOutboxStore
{
    // Raw-SQL identifiers mirror the EF mapping (PascalCase columns, "OutboxMessages"
    // table in the context's schema). If the entity mapping is ever renamed, update these.
    private string TableName => $"\"{db.Schema}\".\"OutboxMessages\"";

    public Task<IReadOnlyList<Guid>> TryClaimBatchAsync(
        int batchSize, string leaseId, TimeSpan leaseDuration, DateTimeOffset now, CancellationToken ct)
    {
        var lockedUntil = now.Add(leaseDuration);

        // {0} = now, {1} = batchSize — parameterized via FormattableStringFactory;
        // identifiers are already inlined into the format string.
        var sql = FormattableStringFactory.Create($$"""
            SELECT "Id"
            FROM {{TableName}}
            WHERE "Status" IN ({{(int)OutboxStatus.Pending}}, {{(int)OutboxStatus.Failed}})
              AND "IsDeleted" = false
              AND ("NextRetryAt" IS NULL OR "NextRetryAt" <= {0})
              AND ("LockedUntil" IS NULL OR "LockedUntil" <= {0})
            ORDER BY "Priority" DESC, "CreatedAt"
            LIMIT {1}
            FOR UPDATE SKIP LOCKED
            """, now, batchSize);

        // ExecuteStrategyAsync wraps the action in a transaction: the SKIP LOCKED
        // select holds row locks until commit, so the lease update can't be raced.
        return db.ExecuteStrategyAsync(async innerCt =>
        {
            var ids = await db.SqlQueryAsync<Guid>(sql, innerCt);
            if (ids.Count == 0)
                return (IReadOnlyList<Guid>)[];

            await db.Set<OutboxMessage>()
                .Where(m => ids.Contains(m.Id))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(m => m.LeaseId, leaseId)
                    .SetProperty(m => m.LockedUntil, lockedUntil), innerCt);

            return ids;
        }, ct);
    }

    public async Task<bool> CompleteAsync(Guid id, string leaseId, DateTimeOffset processedAt, CancellationToken ct)
    {
        var updated = await db.Set<OutboxMessage>()
            .Where(m => m.Id == id && m.LeaseId == leaseId
                && (m.Status == OutboxStatus.Pending || m.Status == OutboxStatus.Failed))
            .ExecuteUpdateAsync(s => s
                .SetProperty(m => m.Status, OutboxStatus.Published)
                .SetProperty(m => m.ProcessedAt, processedAt)
                .SetProperty(m => m.ErrorMessage, (string?)null)
                .SetProperty(m => m.LeaseId, (string?)null)
                .SetProperty(m => m.LockedUntil, (DateTimeOffset?)null), ct);
        return updated > 0;
    }

    public async Task<bool> FailAsync(
        Guid id, string leaseId, OutboxStatus status, int retryCount, string error,
        DateTimeOffset? nextRetryAt, CancellationToken ct)
    {
        var truncated = error.Length > 500 ? error[..500] : error;
        var updated = await db.Set<OutboxMessage>()
            .Where(m => m.Id == id && m.LeaseId == leaseId
                && (m.Status == OutboxStatus.Pending || m.Status == OutboxStatus.Failed))
            .ExecuteUpdateAsync(s => s
                .SetProperty(m => m.Status, status)
                .SetProperty(m => m.RetryCount, retryCount)
                .SetProperty(m => m.ErrorMessage, truncated)
                .SetProperty(m => m.NextRetryAt, nextRetryAt)
                .SetProperty(m => m.LeaseId, (string?)null)
                .SetProperty(m => m.LockedUntil, (DateTimeOffset?)null), ct);
        return updated > 0;
    }

    public async Task ReleaseAsync(Guid id, string leaseId, CancellationToken ct)
    {
        await db.Set<OutboxMessage>()
            .Where(m => m.Id == id && m.LeaseId == leaseId
                && (m.Status == OutboxStatus.Pending || m.Status == OutboxStatus.Failed))
            .ExecuteUpdateAsync(s => s
                .SetProperty(m => m.LeaseId, (string?)null)
                .SetProperty(m => m.LockedUntil, (DateTimeOffset?)null), ct);
    }

    public async Task<bool> RenewLeaseAsync(Guid id, string leaseId, DateTimeOffset lockedUntil, CancellationToken ct)
    {
        var updated = await db.Set<OutboxMessage>()
            .Where(m => m.Id == id && m.LeaseId == leaseId
                && (m.Status == OutboxStatus.Pending || m.Status == OutboxStatus.Failed))
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.LockedUntil, lockedUntil), ct);
        return updated > 0;
    }
}

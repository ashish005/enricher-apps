using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.Infra.Persistence.DbContext.Helper;

namespace Shared.Infra.Messaging;

/// <summary>
/// Producer-side outbox persistence. All row state transitions are conditional
/// ExecuteUpdates fenced on the caller's lease id, so a worker that lost its lease
/// (expired mid-processing, reclaimed by another replica) can never overwrite the
/// new owner's claim. Claiming is a select-then-conditional-update inside one
/// transaction: only rows still unclaimed at update time get leased, which makes
/// the store safe for any number of concurrent worker replicas.
/// </summary>
public interface IOutboxStore
{
    /// <summary>
    /// Claims up to <paramref name="batchSize"/> due rows under <paramref name="leaseId"/>.
    /// Returns the ids actually leased — a row leased by someone else between the
    /// candidate select and the update is simply not returned.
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

public sealed class OutboxStore(CoreDbContext db) : IOutboxStore
{
    public async Task<IReadOnlyList<Guid>> TryClaimBatchAsync(
        int batchSize, string leaseId, TimeSpan leaseDuration, DateTimeOffset now, CancellationToken ct)
    {
        var lockedUntil = now.Add(leaseDuration);

        // Identifiers are resolved from the EF model so the statement targets the
        // right schema/table/columns in every app context (tms, edu, hms, rms).
        var entityType = db.Model.FindEntityType(typeof(OutboxMessage))
            ?? throw new InvalidOperationException($"{nameof(OutboxMessage)} is not mapped on this context.");
        var schema = entityType.GetSchema();
        var table = entityType.GetTableName()
            ?? throw new InvalidOperationException($"{nameof(OutboxMessage)} has no table mapping.");
        var tableName = schema is null ? $"\"{table}\"" : $"\"{schema}\".\"{table}\"";
        string Col(string property) =>
            $"\"{entityType.FindProperty(property)?.GetColumnName() ?? property}\"";

        var sql = $$"""
            SELECT {{Col(nameof(OutboxMessage.Id))}}
            FROM {{tableName}}
            WHERE {{Col(nameof(OutboxMessage.Status))}} IN ({{(int)OutboxStatus.Pending}}, {{(int)OutboxStatus.Failed}})
              AND {{Col(nameof(OutboxMessage.IsDeleted))}} = false
              AND ({{Col(nameof(OutboxMessage.NextRetryAt))}} IS NULL OR {{Col(nameof(OutboxMessage.NextRetryAt))}} <= {0})
              AND ({{Col(nameof(OutboxMessage.LockedUntil))}} IS NULL OR {{Col(nameof(OutboxMessage.LockedUntil))}} <= {0})
            ORDER BY {{Col(nameof(OutboxMessage.Priority))}} DESC, {{Col(nameof(OutboxMessage.CreatedAt))}}
            LIMIT {1}
            FOR UPDATE SKIP LOCKED
            """;

        var strategy = db.Database.CreateExecutionStrategy();
        return await strategy.ExecuteAsync(async innerCt =>
        {
            await using var transaction = await db.Database.BeginTransactionAsync(innerCt);

            // Rows returned here are locked by this transaction until commit, so the
            // lease update below can't be raced — SKIP LOCKED already excluded rows
            // being claimed by other replicas.
            var ids = await db.Database
                .SqlQuery<Guid>(FormattableStringFactory.Create(sql, now, batchSize))
                .ToListAsync(innerCt);

            if (ids.Count == 0)
            {
                await transaction.CommitAsync(innerCt);
                return (IReadOnlyList<Guid>)[];
            }

            await db.Set<OutboxMessage>()
                .Where(m => ids.Contains(m.Id))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(m => m.LeaseId, leaseId)
                    .SetProperty(m => m.LockedUntil, lockedUntil), innerCt);

            await transaction.CommitAsync(innerCt);
            return ids;
        }, ct);
    }

    public async Task<bool> CompleteAsync(Guid id, string leaseId, DateTimeOffset processedAt, CancellationToken ct)
    {
        var updated = await db.Set<OutboxMessage>()
            .Where(m => m.Id == id && m.LeaseId == leaseId && (m.Status == OutboxStatus.Pending || m.Status == OutboxStatus.Failed))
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
            .Where(m => m.Id == id && m.LeaseId == leaseId && (m.Status == OutboxStatus.Pending || m.Status == OutboxStatus.Failed))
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
            .Where(m => m.Id == id && m.LeaseId == leaseId && (m.Status == OutboxStatus.Pending || m.Status == OutboxStatus.Failed))
            .ExecuteUpdateAsync(s => s
                .SetProperty(m => m.LeaseId, (string?)null)
                .SetProperty(m => m.LockedUntil, (DateTimeOffset?)null), ct);
    }

    public async Task<bool> RenewLeaseAsync(Guid id, string leaseId, DateTimeOffset lockedUntil, CancellationToken ct)
    {
        var updated = await db.Set<OutboxMessage>()
            .Where(m => m.Id == id && m.LeaseId == leaseId && (m.Status == OutboxStatus.Pending || m.Status == OutboxStatus.Failed))
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.LockedUntil, lockedUntil), ct);
        return updated > 0;
    }
}

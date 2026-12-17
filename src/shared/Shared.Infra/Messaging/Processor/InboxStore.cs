using Microsoft.EntityFrameworkCore;
using Npgsql;
using Shared.Core;
using Shared.Infra.Persistence.DbContext.Helper;

namespace Shared.Infra.Messaging;

public enum InboxClaimStatus
{
    Acquired = 1,
    AlreadyProcessed = 2,
    AlreadyProcessing = 3,
    DeadLetter = 4,
}

public sealed record InboxClaimResult(InboxClaimStatus Status, Guid? InboxId = null, string? LeaseId = null)
{
    public bool Acquired => Status == InboxClaimStatus.Acquired;
}

/// <summary>
/// Consumer-side dedup/claim store. TryClaimAsync is atomic across replicas via the
/// unique (OrgUnitId, OrgBranchId, MessageId, Consumer) index and saves immediately —
/// the claim must be durable before the handler runs. Terminal-state evaluation and
/// lease (re)acquisition are single conditional updates, so concurrent replicas can't
/// both win a claim.
/// </summary>
public interface IInboxStore
{
    Task<InboxClaimResult> TryClaimAsync(MessageEnvelopeBase envelope, string consumer, string leaseId, DateTimeOffset now, TimeSpan leaseDuration, CancellationToken ct);
}

public sealed class InboxStore(CoreDbContext db) : IInboxStore
{
    public async Task<InboxClaimResult> TryClaimAsync(MessageEnvelopeBase envelope, string consumer, string leaseId, DateTimeOffset now, TimeSpan leaseDuration, CancellationToken ct)
    {
        var inbox = await FindAsync(envelope, consumer, ct);

        if (inbox is null)
        {
            inbox = InboxMessage.Create(
                envelope.MessageId, envelope.MessageType, envelope.OrgId, envelope.OrgBranchId,
                envelope.CorrelationId, envelope.CausationId,
                consumer, leaseId, now, leaseDuration);
            db.Set<InboxMessage>().Add(inbox);
            try
            {
                await db.SaveChangesAsync(ct);
                return new InboxClaimResult(InboxClaimStatus.Acquired, inbox.Id, leaseId);
            }
            catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            {
                // Lost the insert race — another replica claimed first. Detach and re-evaluate.
                db.Entry(inbox).State = EntityState.Detached;
                inbox = await FindAsync(envelope, consumer, ct)
                    ?? throw new InvalidOperationException("Inbox claim conflict but row not found after reload.");
            }
        }

        return await Evaluate(inbox, leaseId, now, leaseDuration, ct);
    }

    /// <summary>
    /// Terminal states short-circuit; reclaimable states go through a conditional
    /// ExecuteUpdate so two replicas racing on an expired lease can't both win —
    /// exactly one UPDATE matches the claimable predicate.
    /// </summary>
    private async Task<InboxClaimResult> Evaluate(InboxMessage inbox, string leaseId, DateTimeOffset now, TimeSpan leaseDuration, CancellationToken ct)
    {
        switch (inbox.Status)
        {
            case InboxStatus.Processed:
                return new InboxClaimResult(InboxClaimStatus.AlreadyProcessed, inbox.Id);
            case InboxStatus.DeadLetter:
                return new InboxClaimResult(InboxClaimStatus.DeadLetter, inbox.Id);
            case InboxStatus.Processing when inbox.LockedUntil.HasValue && inbox.LockedUntil.Value > now:
                return new InboxClaimResult(InboxClaimStatus.AlreadyProcessing, inbox.Id, inbox.CurrentLeaseId);
        }

        var lockedUntil = now.Add(leaseDuration);
        var acquired = await db.Set<InboxMessage>()
            .Where(x => x.Id == inbox.Id && !x.IsDeleted
                && (x.Status == InboxStatus.Received || x.Status == InboxStatus.Failed || x.Status == InboxStatus.None
                    || (x.Status == InboxStatus.Processing && (x.LockedUntil == null || x.LockedUntil <= now))))
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.Status, InboxStatus.Processing)
                .SetProperty(x => x.CurrentLeaseId, leaseId)
                .SetProperty(x => x.LockedUntil, lockedUntil)
                .SetProperty(x => x.AttemptCount, x => x.AttemptCount + 1), ct);

        if (acquired == 1)
        {
            await db.Entry(inbox).ReloadAsync(ct);
            return new InboxClaimResult(InboxClaimStatus.Acquired, inbox.Id, leaseId);
        }

        // Lost the reclaim race (or state changed concurrently) — report current state.
        await db.Entry(inbox).ReloadAsync(ct);
        return inbox.Status switch
        {
            InboxStatus.Processed => new InboxClaimResult(InboxClaimStatus.AlreadyProcessed, inbox.Id),
            InboxStatus.DeadLetter => new InboxClaimResult(InboxClaimStatus.DeadLetter, inbox.Id),
            InboxStatus.Processing when inbox.LockedUntil.HasValue && inbox.LockedUntil.Value > now
                => new InboxClaimResult(InboxClaimStatus.AlreadyProcessing, inbox.Id, inbox.CurrentLeaseId),
            _ => new InboxClaimResult(InboxClaimStatus.AlreadyProcessing, inbox.Id, inbox.CurrentLeaseId),
        };
    }

    private Task<InboxMessage?> FindAsync(MessageEnvelopeBase envelope, string consumer, CancellationToken ct) =>
        db.Set<InboxMessage>().SingleOrDefaultAsync(x =>
            x.OrgUnitId == envelope.OrgId &&
            x.OrgBranchId == envelope.OrgBranchId &&
            x.MessageId == envelope.MessageId &&
            x.Consumer == consumer, ct);
}

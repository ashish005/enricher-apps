using Microsoft.EntityFrameworkCore;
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
/// unique (OrgUnitId, OrgBranchId, MessageId, Consumer) index; Mark* methods mutate the
/// tracked entity without saving so the caller can commit inbox + business changes in
/// one SaveChanges. TryClaimAsync saves immediately — the claim must be durable before
/// the handler runs.
/// </summary>
public interface IInboxStore
{
    Task<InboxClaimResult> TryClaimAsync(MessageEnvelopeBase envelope, string consumer, string leaseId, DateTimeOffset now, TimeSpan leaseDuration, CancellationToken ct);

    /// <summary>Marks processed; caller must SaveChanges. Throws if the lease was lost.</summary>
    Task MarkProcessedAsync(Guid inboxId, string leaseId, DateTimeOffset processedAt, CancellationToken ct);

    /// <summary>Marks failed or dead-lettered; caller must SaveChanges. Throws if the lease was lost.</summary>
    Task MarkFailedAsync(Guid inboxId, string leaseId, string? errorCode, string error, bool deadLetter, CancellationToken ct);
}

public sealed class InboxStore(CoreDbContext db) : IInboxStore
{
    public async Task<InboxClaimResult> TryClaimAsync(MessageEnvelopeBase envelope, string consumer, string leaseId, DateTimeOffset now, TimeSpan leaseDuration, CancellationToken ct)
    {
        var inbox = await FindAsync(envelope, consumer, ct);

        if (inbox is null)
        {
            inbox = InboxMessage.Create(envelope, consumer, leaseId, now, leaseDuration);
            db.Set<InboxMessage>().Add(inbox);
            try
            {
                await db.SaveChangesAsync(ct);
                return new InboxClaimResult(InboxClaimStatus.Acquired, inbox.Id, leaseId);
            }
            catch (DbUpdateException)
            {
                // Lost the insert race — another replica claimed first. Detach and re-evaluate.
                db.Entry(inbox).State = EntityState.Detached;
                inbox = await FindAsync(envelope, consumer, ct)
                    ?? throw new InvalidOperationException("Inbox claim conflict but row not found after reload.");
            }
        }

        return await Evaluate(inbox, leaseId, now, leaseDuration, ct);
    }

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
            default:
                // Pending/Failed/expired Processing → (re)acquire the lease.
                inbox.MarkProcessing(leaseId, now, leaseDuration);
                await db.SaveChangesAsync(ct);
                return new InboxClaimResult(InboxClaimStatus.Acquired, inbox.Id, leaseId);
        }
    }

    public async Task MarkProcessedAsync(Guid inboxId, string leaseId, DateTimeOffset processedAt, CancellationToken ct)
    {
        var inbox = await LoadForUpdateAsync(inboxId, leaseId, ct);
        inbox.MarkProcessed(processedAt);
    }

    public async Task MarkFailedAsync(Guid inboxId, string leaseId, string? errorCode, string error, bool deadLetter, CancellationToken ct)
    {
        var inbox = await LoadForUpdateAsync(inboxId, leaseId, ct);
        inbox.MarkFailed(errorCode, error, deadLetter);
    }

    private async Task<InboxMessage> LoadForUpdateAsync(Guid inboxId, string leaseId, CancellationToken ct)
    {
        var inbox = await db.Set<InboxMessage>().SingleAsync(x => x.Id == inboxId, ct);
        if (inbox.CurrentLeaseId != leaseId)
            throw new InvalidOperationException($"Inbox lease lost. InboxId={inboxId}, LeaseId={leaseId}");
        return inbox;
    }

    private Task<InboxMessage?> FindAsync(MessageEnvelopeBase envelope, string consumer, CancellationToken ct) =>
        db.Set<InboxMessage>().SingleOrDefaultAsync(x =>
            x.OrgUnitId == envelope.OrgId &&
            x.OrgBranchId == envelope.OrgBranchId &&
            x.MessageId == envelope.MessageId &&
            x.Consumer == consumer, ct);
}

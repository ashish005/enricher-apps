using System.ComponentModel.DataAnnotations;

namespace Shared.Core;

/// <summary>
/// Consumer-side dedup/claim record for an inbound <see cref="MessageEnvelopeBase"/>.
/// One row per (OrgUnitId, OrgBranchId, MessageId, Consumer). The unique index makes
/// the claim atomic across replicas; <see cref="LockedUntil"/> lets a crashed worker's
/// message be reclaimed after lease expiry. Not tenant-query-filtered — all access is
/// explicitly scoped by the org/branch predicates in <c>IInboxStore</c>.
/// </summary>
public class InboxMessage : BaseEntityAudit
{
    public Guid Id { get; private set; }

    public Guid OrgUnitId { get; private set; }
    public Guid OrgBranchId { get; private set; }

    public Guid MessageId { get; private set; }
    [StringLength(400)]
    public string MessageType { get; private set; } = string.Empty;

    /// <summary>Logical consumer name (e.g. "notification:request", "outbox:tenant-seed-worker").</summary>
    [StringLength(200)]
    public string Consumer { get; private set; } = string.Empty;

    [StringLength(100)]
    public string? CorrelationId { get; private set; }
    [StringLength(100)]
    public string? CausationId { get; private set; }

    public InboxStatus Status { get; private set; } = InboxStatus.None;
    public DateTimeOffset ReceivedAt { get; private set; }
    public DateTimeOffset? ProcessedAt { get; private set; }

    public int AttemptCount { get; private set; }
    [StringLength(100)]
    public string? LastErrorCode { get; private set; }
    [StringLength(2000)]
    public string? LastError { get; private set; }

    [StringLength(100)]
    public string? CurrentLeaseId { get; private set; }
    public DateTimeOffset? LockedUntil { get; private set; }

    public static InboxMessage Create(MessageEnvelopeBase envelope, string consumer, string leaseId, DateTimeOffset now, TimeSpan leaseDuration)
    {
        return new InboxMessage
        {
            Id = Guid.NewGuid(),
            OrgUnitId = envelope.OrgId,
            OrgBranchId = envelope.OrgBranchId,
            MessageId = envelope.MessageId,
            MessageType = envelope.MessageType,
            Consumer = consumer,
            CorrelationId = envelope.CorrelationId,
            CausationId = envelope.CausationId,
            Status = InboxStatus.Processing,
            AttemptCount = 1,
            ReceivedAt = now,
            CurrentLeaseId = leaseId,
            LockedUntil = now.Add(leaseDuration),
            IsActive = true,
            IsDeleted = false,
            IsLocked = false,
        };
    }

    public void MarkProcessing(string leaseId, DateTimeOffset now, TimeSpan leaseDuration)
    {
        Status = InboxStatus.Processing;
        AttemptCount++;
        CurrentLeaseId = leaseId;
        LockedUntil = now.Add(leaseDuration);
    }

    public void MarkProcessed(DateTimeOffset now)
    {
        Status = InboxStatus.Processed;
        ProcessedAt = now;
        LastError = null;
        LastErrorCode = null;
        ReleaseLease();
    }

    public void MarkFailed(string? errorCode, string error, bool deadLetter)
    {
        Status = deadLetter ? InboxStatus.DeadLetter : InboxStatus.Failed;
        LastErrorCode = errorCode;
        LastError = error;
        ReleaseLease();
    }

    private void ReleaseLease()
    {
        CurrentLeaseId = null;
        LockedUntil = null;
    }
}

public enum InboxStatus
{
    None = 0,
    Received = 1,
    Processing = 2,
    Processed = 3,
    Failed = 4,
    DeadLetter = 5
}
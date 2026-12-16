using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shared.Core;

/// <summary>
/// Transactional outbox row. Written in the same transaction as the business change
/// that produced it; drained by the worker-side outbox processor with lease-based
/// claiming so multiple replicas never double-process a row.
///
/// Envelope vs legacy payloads: rows with <see cref="MessageId"/> != Guid.Empty carry a
/// serialized <see cref="MessageEnvelope{T}"/> in <see cref="Payload"/>; older rows carry
/// the raw payload JSON. OrgUnitId/OrgBranchId are plain columns (not the tenant-filtered
/// base) so worker/system contexts can always see every row; access is scoped explicitly.
/// </summary>
public class OutboxMessage : BaseEntityAudit
{
    public Guid Id { get; set; }

    /// <summary>Empty for legacy rows; set for envelope messages (also the dedup/inbox key).</summary>
    public Guid MessageId { get; set; } = Guid.Empty;

    [StringLength(400)]
    public string MessageType { get; set; } = string.Empty;

    [StringLength(200)]
    public string Destination { get; set; } = string.Empty;

    /// <summary>Internal OrgUnit.Id / OrgBranch.Id carried by the envelope; Guid.Empty for legacy rows.</summary>
    public Guid OrgUnitId { get; set; } = Guid.Empty;
    public Guid OrgBranchId { get; set; } = Guid.Empty;

    [StringLength(100)]
    public string? CorrelationId { get; set; }
    [StringLength(100)]
    public string? CausationId { get; set; }

    /// <summary>Dedup key for downstream consumers; unique per message type.</summary>
    [StringLength(300)]
    public string? IdempotencyKey { get; set; }

    /// <summary>Serialized MessageEnvelope&lt;T&gt; (envelope rows) or raw payload JSON (legacy rows).</summary>
    public string Payload { get; set; } = string.Empty;

    public MessagePriority Priority { get; set; } = MessagePriority.Normal;

    public OutboxStatus Status { get; set; } = OutboxStatus.None;

    public int RetryCount { get; set; }

    /// <summary>Attempt cap snapshot taken from the route at enqueue time.</summary>
    public int MaxAttempts { get; set; } = 5;

    public DateTimeOffset? ProcessedAt { get; set; }
    public DateTimeOffset? NextRetryAt { get; set; }

    [StringLength(500)]
    public string? ErrorMessage { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Lease fields — claimed rows are invisible to other replicas until expiry.
    [StringLength(100)]
    public string? LeaseId { get; set; }
    public DateTimeOffset? LockedUntil { get; set; }
}

public enum OutboxStatus
{
    None = 0,
    Pending = 1,
    Published = 3,
    Failed = 4,
    DeadLetter = 5
}

public enum MessagePriority
{
    Low = 1,
    Normal = 2,
    High = 3,
    Critical = 4
}

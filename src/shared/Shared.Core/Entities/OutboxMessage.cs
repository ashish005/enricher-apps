using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;

namespace Shared.Core.Entities;

public class OutboxMessage : OrgBranchEntityAudit
{
    public Guid Id { get; set; }

    [StringLength(200)]
    public string MessageType { get; set; } = string.Empty;

    [StringLength(200)]
    public string Destination { get; set; } = string.Empty;

    public string Payload { get; set; } = string.Empty;

    public MessagePriority Priority { get; set; } = MessagePriority.Normal;

    public OutboxStatus Status { get; set; } = OutboxStatus.None;

    public int RetryCount { get; set; }

    public DateTimeOffset? ProcessedAt { get; set; }

    [StringLength(500)]
    public string? ErrorMessage { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? NextRetryAt { get; set; }
}

public enum OutboxStatus
{
    None = 0,
    Pending = 1,
    Published = 3,
    Failed = 4,
    DeadLetter = 5
}
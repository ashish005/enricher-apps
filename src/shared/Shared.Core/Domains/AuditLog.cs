using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

namespace Shared.Core.Domains;

/// <summary>
/// Immutable audit trail of create/update/delete/execute actions on domain
/// entities. Staff/system context is stamped from the current tenant principal.
/// </summary>
public class AuditLog : OrgBranchEntityAudit
{
    public int Id { get; set; }

    /// <summary>Type of entity that was changed.</summary>
    [StringLength(100)]
    public string EntityType { get; set; } = null!;

    /// <summary>Primary key of the changed row.</summary>
    [StringLength(100)]
    public string EntityId { get; set; } = null!;

    /// <summary>Audited change action (Create, Update, Delete, Approve, Reject, Execute).</summary>
    [StringLength(50)]
    public string Action { get; set; } = null!;

    /// <summary>Serialised previous state (null for creates).</summary>
    public string? OldValues { get; set; }

    /// <summary>Serialised new state (null for deletes).</summary>
    public string? NewValues { get; set; }

    /// <summary>Serialised changed-field diff (for quick review).</summary>
    public string? ChangedFields { get; set; }

    /// <summary>Free-text reason / ticket reference for the change.</summary>
    [StringLength(500)]
    public string? Reason { get; set; }

    /// <summary>External subject or staff id who made the change.</summary>
    [StringLength(200)]
    public string ChangedBy { get; set; } = null!;

    public DateTimeOffset ChangedAt { get; set; }

    /// <summary>Correlation id linking to the outbox message or job that drove it.</summary>
    [StringLength(100)]
    public string? CorrelationId { get; set; }
}
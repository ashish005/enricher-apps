using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;
using TMS.Enums;

namespace TMS.DomainEntities.Admin;

/// <summary>
/// Staff / admin account for operating the platform (branch operations, finance,
/// support). Identity is external (enricher-ai-extension); this row stores the
/// subject reference and role scoped to org/branch.
/// </summary>
public class StaffAccount : OrgBranchEntityAudit
{
    public int Id { get; set; }

    /// <summary>External identity subject (enricher-ai-extension IdP).</summary>
    [StringLength(200)]
    public string ExternalSubject { get; set; } = null!;

    [StringLength(200)]
    public string EmailId { get; set; } = null!;

    [StringLength(200)]
    public string FullName { get; set; } = null!;

    [StringLength(50)]
    public string? MobileNo { get; set; }

    public StaffRole Role { get; set; } = StaffRole.Viewer;

    /// <summary>Last successful login (UTC).</summary>
    public DateTimeOffset? LastLoginAt { get; set; }

    /// <summary>Number of consecutive failed logins.</summary>
    public int FailedLoginCount { get; set; }

    /// <summary>Account locked until (UTC).</summary>
    public DateTimeOffset? LockedUntil { get; set; }

    /// <summary>Branches this staff member can operate on (JSON array of ids).</summary>
    public string? AllowedBranchIds { get; set; }
}

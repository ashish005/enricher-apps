using Shared.Core.Domains;

namespace Shared.Core.Entities;

/// <summary>
/// Local org-membership projection: links an internal <see cref="OrgUser"/> to an
/// external org (OrgUnitId carries the JWT tenant_id/orgUnitId claim value).
/// Find-or-create on first encounter; IsActive=false or IsDeleted denies access —
/// this row is the orgId verification record used by tenant resolution.
/// Not tenant-query-filtered (mapping table); all access is explicitly scoped.
/// </summary>
public class OrgMember : BaseEntityAudit
{
    public Guid Id { get; set; }

    /// <summary>Internal <see cref="OrgUser"/>.Id this membership belongs to.</summary>
    public Guid OrgUserId { get; set; }

    /// <summary>External org id from the JWT (tenant_id/orgUnitId claim).</summary>
    public Guid OrgUnitId { get; set; }

    /// <summary>External branch ref seen at last sync; Guid.Empty = org-level membership.</summary>
    public Guid OrgBranchId { get; set; }
}

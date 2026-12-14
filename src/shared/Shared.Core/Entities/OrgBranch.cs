using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace Shared.Core.Entities;

/// <summary>
/// Internal branch record mapped from enricher-ai-extension (system of record for
/// tenants/branches). JWT claims carry the external ids (<see cref="OrgIdRef"/> =
/// ai-ext tenant id, <see cref="OrgBranchIdRef"/> = ai-ext branch id); this row is
/// found-or-created per microservice (see tenant entity mapping) and its internal
/// <see cref="Id"/> is what ITenantContext exposes as OrgBranchId so all app entities
/// (OrgBranchEntityAudit) reference one consistent local branch identity.
/// OrgUnitId (audit base) always equals OrgIdRef.
/// </summary>
public class OrgUnit
{
    public Guid Id { get; set; }
    public Guid OrgIdRef { get; set; }
}
public class OrgBranch : OrgEntityAudit
{
    public Guid Id { get; set; }
    public Guid OrgUnitId { get; set; }
    public Guid OrgBranchIdRef { get; set; }

    [StringLength(200)]
    public string? Name { get; set; }

    public int CountryId { get; set; }

    [StringLength(100)]
    public string? TimeZoneId { get; set; }
    public bool SeedApplied { get; set; }
    public DateTimeOffset? SeedAppliedAt { get; set; }

    [StringLength(30)]
    public string? SeedStatus { get; set; }
}

/// <summary>
/// Internal user record mapped from enricher-ai-extension (system of record for
/// accounts/identity — user management is never replicated in apps). JWT sub claim
/// maps to <see cref="AccountIdRef"/>; this row is found-or-created per microservice
/// and its internal <see cref="Id"/> becomes ITenantContext.UserId (audit stamps,
/// CreatedBy) while ExternalSubject preserves the external subject.
/// OrgUnitId (audit base) always equals OrgIdRef.
/// </summary>
public class OrgUser
{
    public Guid Id { get; set; }
    public Guid ExternalUserRef { get; set; }

    [StringLength(200)]
    public string? Name { get; set; }

    [StringLength(200)]
    public string? Email { get; set; }

    [StringLength(30)]
    public string? MobileNo { get; set; }
}

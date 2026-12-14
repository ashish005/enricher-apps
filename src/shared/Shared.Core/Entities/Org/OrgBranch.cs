using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace Shared.Core.Entities;

public class OrgBranch : BaseEntityAudit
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

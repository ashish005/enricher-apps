using System.ComponentModel.DataAnnotations;
using Shared.Core;

namespace TMS.DomainEntities;

/// <summary>
/// Vehicle payout plan. Timing derives from its heads' Frequency; IsDefault is the
/// org fallback when a vehicle has no explicit plan (Phase 6d.3 resolution).
/// </summary>
public class VehiclePayoutPlan : OrgEntityAudit
{
    public int Id { get; set; }

    [StringLength(100)] public string Name { get; set; } = null!;
    [StringLength(50)] public string? Code { get; set; }

    public bool IsDefault { get; set; }

    public virtual ICollection<VehiclePayoutPlanHead> PlanHeads { get; set; } = new List<VehiclePayoutPlanHead>();
}

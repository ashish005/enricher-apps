using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities;

/// <summary>Links a vehicle payout plan to a payout head with basis rules (Phase 6d.3).</summary>
public class VehiclePayoutPlanHead : OrgEntityAudit
{
    public int Id { get; set; }
    public int PlanId { get; set; }
    public int HeadId { get; set; }
    public decimal Amount { get; set; }
    public PayoutBasisEnum BasedOn { get; set; }
    public PayoutFrequencyEnum Frequency { get; set; }

    /// <summary>PerKm consumption mode when <see cref="BasedOn"/> is PerKm. Null = Total.</summary>
    public MileageModeEnum? MileageMode { get; set; }

    /// <summary>Revenue rows consumed when <see cref="BasedOn"/> is RevenueShare. Null = TrackerReceipts.</summary>
    public RevenueSourceEnum? RevenueSource { get; set; }

    /// <summary>When set, head applies only if the assigned RentalPlan includes this feature.</summary>
    public PlanIncludeEnum? RequiredPlanInclude { get; set; }

    public virtual VehiclePayoutPlan Plan { get; set; } = null!;
    public virtual VehiclePayoutHead Head { get; set; } = null!;
}

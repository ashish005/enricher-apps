using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities.Rental;

/// <summary>Rider activity history entry.</summary>
public class RenterActivity : OrgEntityAudit
{
    public int Id { get; set; }
    public Guid RenterId { get; set; }

    [StringLength(100)] public string Action { get; set; } = null!;
    [StringLength(500)] public string? Details { get; set; }
    public DateTimeOffset Timestamp { get; set; }

    [ForeignKey("RenterId")] public virtual Rider Renter { get; set; } = null!;
}

/// <summary>Rider referral tracking. Reward matures after the referee's first completed, settled agreement.</summary>
public class RenterReferral : OrgEntityAudit
{
    public int Id { get; set; }

    [StringLength(20)] public string ReferralRef { get; set; } = null!;
    public Guid ReferrerRenterId { get; set; }
    public Guid RefereeRenterId { get; set; }

    [StringLength(50)] public string ReferralCode { get; set; } = null!;
    public decimal RewardAmount { get; set; }
    public ReferralStatus ReferralState { get; set; } = ReferralStatus.Pending;
    public DateTimeOffset? RewardedAt { get; set; }

    [ForeignKey("ReferrerRenterId")] public virtual Rider Referrer { get; set; } = null!;
    [ForeignKey("RefereeRenterId")] public virtual Rider Referee { get; set; } = null!;
}

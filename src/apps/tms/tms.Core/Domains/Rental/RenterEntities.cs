using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities.Rental
{
    /// <summary>Renter activity history entry.</summary>
    public class RenterActivity : OrgEntityAudit
    {
        public int Id { get; set; }
        public Guid RenterId { get; set; }
        [StringLength(100)] public string Action { get; set; } = null!;
        [StringLength(500)] public string? Details { get; set; }
        public DateTime Timestamp { get; set; }
        [ForeignKey("RenterId")] public virtual Rider Renter { get; set; } = null!;
    }

    /// <summary>Renter referral tracking.</summary>
    public class RenterReferral : OrgEntityAudit
    {
        public int Id { get; set; }
        [StringLength(20)] public string ReferralRef { get; set; } = null!;
        public Guid ReferrerRenterId { get; set; }
        public Guid RefereeRenterId { get; set; }
        [StringLength(50)] public string ReferralCode { get; set; } = null!;
        public decimal RewardAmount { get; set; }
        public ReferralStatus ReferralState { get; set; } = ReferralStatus.Pending;
        public DateTime? RewardedAt { get; set; }
        [ForeignKey("ReferrerRenterId")] public virtual Rider Referrer { get; set; } = null!;
        [ForeignKey("RefereeRenterId")] public virtual Rider Referee { get; set; } = null!;
    }

    /// <summary>Renter notification.</summary>
    public class RenterNotification : OrgEntityAudit
    {
        public int Id { get; set; }
        public Guid RenterId { get; set; }
        [StringLength(20)] public string Channel { get; set; } = "APP";
        [StringLength(200)] public string Title { get; set; } = null!;
        [StringLength(1000)] public string Message { get; set; } = null!;
        [StringLength(50)] public string Type { get; set; } = null!;
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
        public DateTime CreatedAt { get; set; }
        [ForeignKey("RenterId")] public virtual Rider Renter { get; set; } = null!;
    }
}

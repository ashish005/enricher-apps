using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
using TMS.DomainEntities.Rental;

namespace TMS.DomainEntities
{
    public class Rider: OrgEntityAudit
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; } = null!;
        public string MobileNo { get; set; } = null!;
        public string EmailId { get; set; } = null!;
        public virtual User User { get; set; } = null!;

        // ==================== Rental Fields ====================
        [StringLength(100)] public string? City { get; set; }
        [StringLength(200)] public string? LocationLabel { get; set; }
        public bool LocationConsent { get; set; }
        public bool ContactsConsent { get; set; }
        public DateTime? ConsentUpdatedAt { get; set; }
        [StringLength(50)] public string? ReferralCode { get; set; }
        public decimal WalletCredits { get; set; }
        public DateTime? RegistrationDate { get; set; }

        // Navigation to Rental entities
        public virtual RenterKyc? Kyc { get; set; } = null!;
        public virtual ICollection<RenterActivity> Activities { get; set; } = new List<RenterActivity>();
        public virtual ICollection<RentalAgreement> Agreements { get; set; } = new List<RentalAgreement>();
        public virtual ICollection<RentalPayment> Payments { get; set; } = new List<RentalPayment>();
        public virtual ICollection<RenterReferral> ReferralsMade { get; set; } = new List<RenterReferral>();
        public virtual ICollection<RenterReferral> ReferralsReceived { get; set; } = new List<RenterReferral>();
        public virtual ICollection<RenterNotification> Notifications { get; set; } = new List<RenterNotification>();
        public virtual ICollection<RentalDamage> DamageRecords { get; set; } = new List<RentalDamage>();
        public virtual ICollection<KycDocument> KycDocuments { get; set; } = new List<KycDocument>();
    }
}

using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
using TMS.DomainEntities.Rental;

namespace TMS.DomainEntities;

/// <summary>
/// Rental rider. Identity is separate from employee users: ExternalSubject is the
/// IdP-issued rider subject (OTP-verified by enricher-ai-extension/IdP, Phase 6.1);
/// UserId is an optional link to the synced enricher-ai-extension account.
/// MobileNo/EmailId are contact channels, never identity keys. Wallet balance
/// lives in enricher-ai-extension (no local wallet fields).
/// </summary>
public class Rider : OrgEntityAudit
{
    public Guid Id { get; set; }

    /// <summary>IdP subject for this rider; set at registration, never changed.</summary>
    [StringLength(200)]
    public string? ExternalSubject { get; set; }

    /// <summary>Optional link to enricher-ai-extension account id after sync.</summary>
    public Guid? UserId { get; set; }

    [StringLength(200)]
    public string Name { get; set; } = null!;

    [StringLength(30)]
    public string MobileNo { get; set; } = null!;

    [StringLength(200)]
    public string EmailId { get; set; } = null!;

    // ==================== Rental Fields ====================
    [StringLength(100)] public string? City { get; set; }
    [StringLength(200)] public string? LocationLabel { get; set; }
    public bool LocationConsent { get; set; }
    public bool ContactsConsent { get; set; }
    public DateTimeOffset? ConsentUpdatedAt { get; set; }

    [StringLength(50)] public string? ReferralCode { get; set; }
    public DateTimeOffset? RegistrationDate { get; set; }

    // Navigation to Rental entities
    public virtual RenterIdentityVerification? IdentityVerification { get; set; }
    public virtual ICollection<RenterActivity> Activities { get; set; } = new List<RenterActivity>();
    public virtual ICollection<RentalAgreement> Agreements { get; set; } = new List<RentalAgreement>();
    public virtual ICollection<RentalPayment> Payments { get; set; } = new List<RentalPayment>();
    public virtual ICollection<RenterReferral> ReferralsMade { get; set; } = new List<RenterReferral>();
    public virtual ICollection<RenterReferral> ReferralsReceived { get; set; } = new List<RenterReferral>();
    public virtual ICollection<RentalDamage> DamageRecords { get; set; } = new List<RentalDamage>();
    public virtual ICollection<VerificationDocument> VerificationDocuments { get; set; } = new List<VerificationDocument>();
}

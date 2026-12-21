using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

namespace TMS.DomainEntities;

/// <summary>
/// Customer (CLIENT org user type) self-service identity.
/// Identity is separate from employee users: ExternalSubject is the
/// IdP-issued customer subject (OTP-verified by enricher-ai-extension/IdP);
/// UserId is an optional link to the synced enricher-ai-extension account.
/// MobileNo/EmailId are contact channels, never identity keys.
/// </summary>
public class Customer : OrgEntityAudit
{
    public Guid Id { get; set; }

    /// <summary>IdP subject for this customer; set at registration, never changed.</summary>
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

    [StringLength(100)] public string? City { get; set; }
    [StringLength(200)] public string? LocationLabel { get; set; }
    public bool LocationConsent { get; set; }
    public bool ContactsConsent { get; set; }
    public DateTimeOffset? ConsentUpdatedAt { get; set; }

    [StringLength(50)] public string? ReferralCode { get; set; }
    public DateTimeOffset? RegistrationDate { get; set; }

    public virtual ICollection<CustomerActivity> Activities { get; set; } = new List<CustomerActivity>();
}

public class CustomerActivity : OrgEntityAudit
{
    public int Id { get; set; }
    public Guid CustomerId { get; set; }
    public string Action { get; set; } = null!;
    public string? Details { get; set; }
    public DateTimeOffset Timestamp { get; set; }

    [ForeignKey("CustomerId")]
    public virtual Customer Customer { get; set; } = null!;
}

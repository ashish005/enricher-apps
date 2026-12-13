using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities.Rental;

/// <summary>
/// Rider identity-verification profile. One-to-one with Rider. Region-neutral:
/// required documents resolve from DocumentType rows by CountryCode + category.
/// Verification hard-gates agreement activation (Phase 6e.1) — BAL-computed fields
/// (AllDocumentsVerified) are never set from client payloads.
/// </summary>
public class RenterIdentityVerification : OrgEntityAudit
{
    public int Id { get; set; }
    public Guid RenterId { get; set; }

    public IdentityVerificationStatus Status { get; set; } = IdentityVerificationStatus.Pending;

    /// <summary>Every required DocumentType for the rider's country has a Verified document. BAL-computed.</summary>
    public bool AllDocumentsVerified { get; set; }

    public bool BackgroundCheckDone { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    /// <summary>Verification validity end (calendar date).</summary>
    public DateOnly? ExpiresAt { get; set; }

    /// <summary>Country code (ISO 3166-1 alpha-2).</summary>
    [StringLength(2)]
    public string? CountryCode { get; set; }

    /// <summary>Additional metadata (JSON).</summary>
    public string? Metadata { get; set; }

    [ForeignKey("RenterId")]
    public virtual Rider Renter { get; set; } = null!;

    public virtual ICollection<VerificationDocument> Documents { get; set; } = new List<VerificationDocument>();
}

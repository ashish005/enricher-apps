using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

using TMS.Enums;

namespace TMS.DomainEntities.Rental;

/// <summary>
/// Rider verification document uploaded against a DocumentType. Staff verify/reject
/// each document; rejection requires a reason and notifies the rider.
/// </summary>
public class VerificationDocument : OrgEntityAudit
{
    public int Id { get; set; }

    public int DocumentTypeId { get; set; }
    public Guid RenterId { get; set; }
    public Guid? CustomerId { get; set; }
    public int? IdentityVerificationId { get; set; }

    /// <summary>Primary document number/identifier (the field marked required in FieldSchema).</summary>
    [StringLength(100)]
    public string DocumentNumber { get; set; } = null!;

    [StringLength(100)]
    public string? DocumentNumberMasked { get; set; }

    [StringLength(500)]
    public string? FrontPhoto { get; set; }

    [StringLength(500)]
    public string? BackPhoto { get; set; }

    public bool OtpVerified { get; set; }
    public DateTimeOffset? OtpVerifiedAt { get; set; }

    public VerificationDocumentStatus Status { get; set; } = VerificationDocumentStatus.Pending;

    /// <summary>Verified by (staff external subject or "system").</summary>
    [StringLength(100)]
    public string? VerifiedBy { get; set; }

    public DateTimeOffset? VerifiedAt { get; set; }

    [StringLength(500)]
    public string? RejectionReason { get; set; }

    /// <summary>Document expiry calendar date.</summary>
    public DateOnly? ExpiresAt { get; set; }

    /// <summary>Normalized field values per DocumentType.FieldSchema (JSON).</summary>
    public string? FieldValues { get; set; }

    /// <summary>Raw provider/OCR response or extra data not covered by FieldValues (JSON).</summary>
    public string? Metadata { get; set; }

    [ForeignKey("DocumentTypeId")]
    public virtual DocumentType DocumentType { get; set; } = null!;

    [ForeignKey("RenterId")]
    public virtual Rider Renter { get; set; } = null!;

    [ForeignKey("CustomerId")]
    public virtual Customer? Customer { get; set; }

    [ForeignKey("IdentityVerificationId")]
    public virtual RenterIdentityVerification? IdentityVerification { get; set; }
}

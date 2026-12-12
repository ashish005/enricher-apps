using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities.Rental
{
    /// <summary>
    /// KYC document uploaded by renter. Supports country-specific document types.
    /// </summary>
    public class KycDocument : OrgEntityAudit
    {
        public int Id { get; set; }

        public int DocumentTypeId { get; set; }
        public Guid RenterId { get; set; }
        public int? RenterKycId { get; set; }

        /// <summary>Primary document number/identifier (the field marked required in FieldSchema).</summary>
        [StringLength(100)]
        public string DocumentNumber { get; set; } = null!;

        /// <summary>Masked version for display.</summary>
        [StringLength(100)]
        public string? DocumentNumberMasked { get; set; }

        /// <summary>Front side photo URL.</summary>
        [StringLength(500)]
        public string? FrontPhoto { get; set; }

        /// <summary>Back side photo URL.</summary>
        [StringLength(500)]
        public string? BackPhoto { get; set; }

        /// <summary>Whether OTP verification was completed.</summary>
        public bool OtpVerified { get; set; }

        public DateTime? OtpVerifiedAt { get; set; }

        /// <summary>Verification status.</summary>
        public DocumentStatus Status { get; set; } = DocumentStatus.Pending;

        /// <summary>Verified by (staff user ID or system).</summary>
        [StringLength(100)]
        public string? VerifiedBy { get; set; }

        public DateTime? VerifiedAt { get; set; }

        /// <summary>Rejection reason if status is Rejected.</summary>
        [StringLength(500)]
        public string? RejectionReason { get; set; }

        /// <summary>Document expiry date (if the document type has an expiry field).</summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Normalized values for all fields defined in DocumentType.FieldSchema
        /// (JSON object, e.g. {"expiryDate":"2030-01-01","category":"Permanent"}).
        /// </summary>
        public string? FieldValues { get; set; }

        /// <summary>Raw provider/OCR response or extra data not covered by FieldValues (JSON).</summary>
        public string? Metadata { get; set; }

        // Navigation
        [ForeignKey("DocumentTypeId")]
        public virtual DocumentType DocumentType { get; set; } = null!;

        [ForeignKey("RenterId")]
        public virtual Rider Renter { get; set; } = null!;

        [ForeignKey("RenterKycId")]
        public virtual RenterKyc? RenterKyc { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities.Rental
{
    /// <summary>
    /// Renter KYC profile. One-to-one with Rider.
    /// Country-agnostic: required documents are resolved from DocumentType
    /// rows filtered by CountryCode + DocumentCategory — no country-specific
    /// fields or entities exist here.
    /// </summary>
    public class RenterKyc : OrgEntityAudit
    {
        public int Id { get; set; }

        public Guid RenterId { get; set; }

        /// <summary>Overall KYC status.</summary>
        public KycStatus Status { get; set; } = KycStatus.Pending;

        /// <summary>
        /// Whether every required DocumentType (for the renter's CountryCode)
        /// has at least one Verified KycDocument. Computed by BAL — never set directly.
        /// </summary>
        public bool AllDocumentsVerified { get; set; }

        /// <summary>Whether background check is done.</summary>
        public bool BackgroundCheckDone { get; set; }

        /// <summary>KYC completion timestamp.</summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>KYC expiry date (if applicable).</summary>
        public DateTime? ExpiresAt { get; set; }

        /// <summary>Country code for KYC (ISO 3166-1 alpha-2).</summary>
        [StringLength(2)]
        public string? CountryCode { get; set; }

        /// <summary>Additional KYC metadata (JSON).</summary>
        public string? Metadata { get; set; }

        // Navigation
        [ForeignKey("RenterId")]
        public virtual Rider Renter { get; set; } = null!;

        public virtual ICollection<KycDocument> Documents { get; set; } = new List<KycDocument>();
    }
}

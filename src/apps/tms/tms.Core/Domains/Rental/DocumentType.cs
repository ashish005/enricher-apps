using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities.Rental
{
    /// <summary>
    /// Document type master data for KYC verification.
    /// Fully generic: a document type is defined by data (code, category,
    /// country scope, field schema), never by entity structure. Any country's
    /// documents are supported by inserting rows — no schema or code changes.
    /// </summary>
    public class DocumentType : OrgEntityAudit
    {
        public int Id { get; set; }

        /// <summary>Unique code (e.g., NATIONAL_ID, PASSPORT, DRIVING_LICENCE).</summary>
        [StringLength(50)]
        public string Code { get; set; } = null!;

        /// <summary>Display name shown to users (e.g., "National ID Card", "Passport").</summary>
        [StringLength(100)]
        public string Name { get; set; } = null!;

        /// <summary>Generic category — drives which slots a document fills in KYC.</summary>
        public DocumentCategory Category { get; set; }

        /// <summary>Country code (ISO 3166-1 alpha-2, e.g., IN, US, GB). Null = applies to all countries.</summary>
        [StringLength(2)]
        public string? CountryCode { get; set; }

        /// <summary>Whether this document is mandatory for KYC in its scope.</summary>
        public bool IsRequired { get; set; }

        /// <summary>Whether document requires photo upload.</summary>
        public bool RequiresPhoto { get; set; } = true;

        /// <summary>How the document is verified.</summary>
        public VerificationMethod VerificationMethod { get; set; } = VerificationMethod.ManualReview;

        /// <summary>
        /// Validation regex for the primary document number (e.g., passport format).
        /// Null = no format validation.
        /// </summary>
        [StringLength(200)]
        public string? ValidationPattern { get; set; }

        /// <summary>
        /// JSON schema describing the document's fields, e.g.
        /// [{"name":"number","label":"Document Number","type":"text","required":true},
        ///  {"name":"expiryDate","type":"date","required":true},
        ///  {"name":"category","type":"select","options":["Permanent","Learner"]}]
        /// Drives dynamic forms and extracted-data validation per document type.
        /// </summary>
        public string? FieldSchema { get; set; }

        /// <summary>Display order for UI.</summary>
        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation
        public virtual ICollection<KycDocument> Documents { get; set; } = new List<KycDocument>();
    }
}

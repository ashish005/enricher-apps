using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
using Shared.Core.Enums;

namespace Shared.Core.Entities;

/// <summary>
/// Document type master data for verification workflows (shared master — any
/// microservice can adopt it; per-org rows seeded from catalogs). Fully generic:
/// a document type is defined by data (code, category, field schema), never by
/// entity structure. Jurisdiction scope lives in the seeded rows themselves
/// (org-scoped copies), not in schema.
/// </summary>
public class DocumentType : OrgEntityAudit
{
    public int Id { get; set; }

    /// <summary>Unique code (e.g., NATIONAL_ID, PASSPORT, DRIVING_LICENCE).</summary>
    [StringLength(50)] public string Code { get; set; } = null!;

    /// <summary>Display name shown to users (e.g., "National ID Card", "Passport").</summary>
    [StringLength(100)] public string Name { get; set; } = null!;

    /// <summary>Generic category — drives which slots a document fills in KYC.</summary>
    public DocumentCategory Category { get; set; }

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
}

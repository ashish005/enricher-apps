using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace TMS.DomainEntities;

/// <summary>
/// Inspection checklist/certificate head. Certificate heads map to a certification
/// type and may be country-filtered (Tier C); recurring heads auto-schedule
/// (Phase 5 item 5 / 6d.1). Fuel applicability via InspectionHeadFuelType rows.
/// </summary>
public class VehicleInspectionHead : OrgEntityAudit
{
    public int Id { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    public bool CertificateRequired { get; set; }

    /// <summary>Recurrence interval in months; null = one-off/manual schedule only.</summary>
    public int? RecurringMonths { get; set; }

    /// <summary>Linked certification type for CertificateRequired heads (seeded Tier C).</summary>
    public int? CertificateTypeId { get; set; }

    /// <summary>Country filter for certificate heads; null = all countries.</summary>
    public int? CountryId { get; set; }

    public virtual VehicleCertificateType? CertificateType { get; set; }
}

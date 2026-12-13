using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace TMS.DomainEntities;

/// <summary>
/// Fleet driver. Identity lives in enricher-ai-extension; this row stores only the
/// external subject (synced by the account-sync worker, Phase 6c). No local user row.
/// </summary>
public class Driver : OrgEntityAudit
{
    public Guid Id { get; set; }

    /// <summary>External identity subject (enricher-ai-extension); null until account sync.</summary>
    [StringLength(200)]
    public string? ExternalSubject { get; set; }

    // Contact channel for account provisioning (Phase 6c); never identity keys.
    [StringLength(200)] public string? FullName { get; set; }
    [StringLength(200)] public string? EmailId { get; set; }
    [StringLength(30)] public string? MobileNo { get; set; }

    public int PlanId { get; set; }
    public int LicenseTypeId { get; set; }

    [StringLength(50)]
    public string LicenseNumber { get; set; } = null!;

    public DateOnly LicenseValidity { get; set; }
    public int? LicenseDocumentId { get; set; }
    public int? ShiftId { get; set; }
    public int Experience { get; set; }
    public DateOnly InsuranceValidity { get; set; }
    public DateOnly JoiningDate { get; set; }

    public virtual DriverPayoutPlan Plan { get; set; } = null!;
    public virtual LicenseType LicenseType { get; set; } = null!;
    public virtual TransportShift? Shift { get; set; }
}

using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
using Shared.Core.Enums;
using TMS.Enums;

namespace TMS.DomainEntities;

/// <summary>
/// Inspection schedule obligation for one vehicle+head. Charges/provider are copied
/// from the head template at creation; payment executes in enricher-ai-extension.
/// </summary>
public class VehicleInspectionSchedule : OrgEntityAudit
{
    public int Id { get; set; }
    public int InspectionHeadId { get; set; }
    public int VehicleId { get; set; }

    /// <summary>Expected charge snapshot (currency per branch country seed).</summary>
    public decimal Amount { get; set; }

    /// <summary>Due calendar date in branch zone.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Display-text service provider/workshop.</summary>
    [StringLength(200)]
    public string? ServiceProvider { get; set; }

    /// <summary>External party ref (workshop/vendor in enricher-ai-extension).</summary>
    [StringLength(100)]
    public string? ExternalPartyRef { get; set; }

    /// <summary>External finance-document ref (bill) in enricher-ai-extension.</summary>
    public int? BillDocId { get; set; }

    public PaymentMethod Mode { get; set; }

    [StringLength(100)]
    public string? ExternalPaymentRef { get; set; }

    [StringLength(100)]
    public string? ExternalVoucherRef { get; set; }

    public ServiceStatusEnum ServiceStatus { get; set; }

    public virtual VehicleInspectionHead InspectionHead { get; set; } = null!;
    public virtual Vehicle Vehicle { get; set; } = null!;
}

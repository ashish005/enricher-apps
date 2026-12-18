using System.ComponentModel.DataAnnotations;
using Shared.Core;
using TMS.Enums;

namespace TMS.DomainEntities;

/// <summary>
/// Vehicle-owner payout for a period. tms calculates what is due; enricher-ai-extension
/// executes payment and voucher posting — refs + confirmed amount are stored here.
/// </summary>
public class VehiclePayout : OrgEntityAudit
{
    public int Id { get; set; }
    public int VehicleId { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public DateOnly DueDate { get; set; }
    public decimal OtherDeduction { get; set; }
    public decimal OtherPayble { get; set; }
    public DateTimeOffset? PaidDate { get; set; }

    /// <summary>Amount confirmed paid by enricher-ai-extension (worker-synced ordinal).</summary>
    public decimal ConfirmedPaidAmount { get; set; }

    public PaymentMethod Mode { get; set; }

    /// <summary>Draft, Calculated, ConfirmedPaid, or Failed.</summary>
    [StringLength(30)]
    public string PayoutStatus { get; set; } = "Calculated";

    /// <summary>Unique guard key ({Year}:{Month}:{VehicleId}).</summary>
    [StringLength(120)]
    public string IdempotencyKey { get; set; } = null!;

    [StringLength(100)]
    public string? ExternalPaymentRef { get; set; }

    [StringLength(100)]
    public string? ExternalVoucherRef { get; set; }

    [StringLength(100)]
    public string? ExternalPayslipRef { get; set; }

    [Timestamp]
    public uint Version { get; set; }

    [StringLength(300)]
    public string? Remark { get; set; }

    public virtual Vehicle Vehicle { get; set; } = null!;
    public virtual ICollection<VehiclePayoutDetail> PayoutDetails { get; set; } = new List<VehiclePayoutDetail>();

    public decimal NetPaidAmount() => ConfirmedPaidAmount;
    public decimal NetDueAmount() => PayoutDetails.Where(r => r.IsActive).Sum(r => r.NetAmount);
}

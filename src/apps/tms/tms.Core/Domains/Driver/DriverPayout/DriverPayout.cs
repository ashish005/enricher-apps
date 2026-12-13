using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
using Shared.Core.Enums;

namespace TMS.DomainEntities;

/// <summary>
/// Driver payout for a period. tms calculates what is due; enricher-ai-extension
/// executes payment and voucher posting — refs + confirmed amount are stored here.
/// </summary>
public class DriverPayout : OrgEntityAudit
{
    public int Id { get; set; }
    public Guid DriverId { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
    public decimal OtherDeduction { get; set; }
    public decimal OtherPayble { get; set; }
    public DateOnly DueDate { get; set; }
    public DateTimeOffset? PaidDate { get; set; }

    /// <summary>Amount confirmed paid by enricher-ai-extension (worker-synced ordinal).</summary>
    public decimal ConfirmedPaidAmount { get; set; }

    public PaymentMethod Mode { get; set; }

    [StringLength(100)]
    public string? ExternalPaymentRef { get; set; }

    [StringLength(100)]
    public string? ExternalVoucherRef { get; set; }

    [StringLength(100)]
    public string? ExternalPayslipRef { get; set; }

    [StringLength(300)]
    public string? Remark { get; set; }

    public virtual Driver Driver { get; set; } = null!;
    public virtual ICollection<DriverPayoutDetail> PayoutDetails { get; set; } = new List<DriverPayoutDetail>();

    public decimal NetPaidAmount() => ConfirmedPaidAmount;
    public decimal NetDueAmount() => PayoutDetails.Where(r => r.IsActive).Sum(r => r.NetAmount);
}

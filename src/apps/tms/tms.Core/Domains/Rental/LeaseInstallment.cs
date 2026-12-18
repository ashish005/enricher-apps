using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;
using TMS.Enums;

namespace TMS.DomainEntities.Rental;

/// <summary>
/// Monthly billing installment generated for lease agreements under Rolling,
/// Upfront, or Milestone schedules. Guarded by IdempotencyKey so background
/// workers cannot emit duplicate charges for the same cycle.
/// </summary>
public class LeaseInstallment : OrgBranchEntityAudit
{
    public int Id { get; set; }

    public int AgreementId { get; set; }

    [StringLength(20)]
    public string AgreementRef { get; set; } = null!;

    public Guid RenterId { get; set; }

    public int InstallmentNumber { get; set; }
    public DateOnly DueDate { get; set; }

    public decimal Amount { get; set; }

    [StringLength(3)]
    public string CurrencyCode { get; set; } = null!;

    /// <summary>Pending, Paid, or Overdue.</summary>
    [StringLength(20)]
    public string Status { get; set; } = "Pending";

    public DateTimeOffset? PaidAt { get; set; }

    [StringLength(50)]
    public string? TransactionId { get; set; }

    /// <summary>Unique guard key ({AgreementId}:{InstallmentNumber}).</summary>
    [StringLength(100)]
    public string IdempotencyKey { get; set; } = null!;

    [Timestamp]
    public uint Version { get; set; }

    [ForeignKey(nameof(AgreementId))]
    public virtual RentalAgreement Agreement { get; set; } = null!;

    [ForeignKey(nameof(RenterId))]
    public virtual Rider Renter { get; set; } = null!;
}
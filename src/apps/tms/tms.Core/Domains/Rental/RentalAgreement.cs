using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;
using TMS.DomainEntities.Rental.Events;
using TMS.Enums;

namespace TMS.DomainEntities.Rental;

/// <summary>
/// Rental agreement between rider and vehicle; supports rent and lease.
/// Branch-level transactional entity (org-wide visibility — no country column).
/// Terms snapshot at creation: plan fields, currency, installment mode.
/// All instants are DateTimeOffset; lifecycle timestamps are system-written only.
/// </summary>
public class RentalAgreement : OrgBranchEntityAudit
{
    public int Id { get; set; }

    /// <summary>Human-readable agreement reference (e.g., RA-2026-1001).</summary>
    [StringLength(20)] public string AgreementRef { get; set; } = null!;
    public AgreementType AgreementType { get; set; }
    public CustomerType CustomerType { get; set; }

    public Guid RenterId { get; set; }
    public int RentalVehicleModelId { get; set; }
    public int? RentalPlanId { get; set; }

    /// <summary>Rental duration in days (rent) or months (lease).</summary>
    public int Duration { get; set; }

    /// <summary>Duration unit: "days" for rent, "months" for lease.</summary>
    [StringLength(10)] public string DurationUnit { get; set; } = "days";
    public decimal Rate { get; set; }
    public decimal SecurityDeposit { get; set; }
    public decimal TotalPayable { get; set; }
    public bool TermsAccepted { get; set; }

    /// <summary>ISO-4217 currency snapshot from creator branch country seed.</summary>
    [StringLength(3)]
    public string CurrencyCode { get; set; } = null!;

    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

    [StringLength(50)] public string? TransactionId { get; set; }

    public RentalStatus AgreementStatus { get; set; } = RentalStatus.Pending;

    /// <summary>Installment generation mode snapshotted from plan at activation (lease).</summary>
    public InstallmentGenerationMode InstallmentGenerationMode { get; set; } = InstallmentGenerationMode.Rolling;

    public int? AllottedVehicleId { get; set; }

    [StringLength(20)] public string? AllottedRegNumber { get; set; }

    [StringLength(20)] public string? AllottedFleetCode { get; set; }

    /// <summary>Driver assigned (cab/travel rentals). Null = self-drive.</summary>
    public Guid? AssignedDriverId { get; set; }

    public int? PickupLocationId { get; set; }
    public int? DropoffLocationId { get; set; }

    public DateTimeOffset? PickupAt { get; set; }
    public DateTimeOffset? DropoffAt { get; set; }
    public DateTimeOffset AgreementDate { get; set; }
    public DateTimeOffset? StartAt { get; set; }
    public DateTimeOffset? ExpiryAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }

    [StringLength(500)] public string? AllotmentPhotos { get; set; }

    [StringLength(500)] public string? AllotmentCondition { get; set; }

    /// <summary>Exchange history (JSON array of vehicle exchanges).</summary>
    public string? ExchangeHistory { get; set; }

    /// <summary>Reminder timestamps sent (JSON object).</summary>
    public string? RemindersSent { get; set; }

    /// <summary>IoT events log (JSON array).</summary>
    public string? IotEvents { get; set; }

    /// <summary>Early termination details (JSON).</summary>
    [Column(TypeName = "jsonb")]
    public string? TerminationDetails { get; set; }

    public decimal? EarlyTerminationFeePct { get; set; }

    [StringLength(500)]
    public string? TerminationReason { get; set; }

    public decimal? TerminationFeeAmount { get; set; }
    public DateTimeOffset? TerminatedAt { get; set; }

    /// <summary>Late fees accrued by LateFeeAccrual automation worker.</summary>
    public decimal LateFeeAccrued { get; set; }

    [StringLength(20)]
    public string DepositRefundStatus { get; set; } = "None";

    public int? IncludedMileageKm { get; set; }
    public decimal? ExcessMileageRate { get; set; }

    /// <summary>Server-computed dropoff − pickup odometer; null until dropoff reading recorded.</summary>
    public int? TotalMileageUsedKm { get; set; }

    /// <summary>Staff-recorded odometer at pickup (activation).</summary>
    public int? PickupOdometerKm { get; set; }

    /// <summary>Staff-recorded odometer at dropoff (completion).</summary>
    public int? DropoffOdometerKm { get; set; }

    public int? PickupFuelLevelPct { get; set; }
    public int? DropoffFuelLevelPct { get; set; }

    [ForeignKey("RenterId")]
    public virtual Rider Renter { get; set; } = null!;

    [ForeignKey("RentalVehicleModelId")]
    public virtual RentalVehicleModel Model { get; set; } = null!;

    [ForeignKey("RentalPlanId")]
    public virtual RentalPlan? Plan { get; set; }

    [ForeignKey("AllottedVehicleId")]
    public virtual RentalVehicle? AllottedVehicle { get; set; }

    [ForeignKey("PickupLocationId")]
    public virtual ServiceLocation? PickupLocation { get; set; }

    [ForeignKey("DropoffLocationId")]
    public virtual ServiceLocation? DropoffLocation { get; set; }

    public virtual ICollection<RentalPayment> Payments { get; set; } = new List<RentalPayment>();
    public virtual ICollection<RentalDamage> DamageRecords { get; set; } = new List<RentalDamage>();
    public virtual ICollection<RentalRecharge> Recharges { get; set; } = new List<RentalRecharge>();

    /// <summary>
    /// Transitions the agreement lifecycle status and records a domain event so
    /// downstream consumers (notifications, finance, analytics) are eventually
    /// consistent via the transactional outbox.
    /// </summary>
    public void TransitionTo(RentalStatus newStatus)
    {
        if (AgreementStatus == newStatus) return;
        var previous = AgreementStatus;
        AgreementStatus = newStatus;
        AddDomainEvent(new RentalAgreementStatusChanged
        {
            AgreementId = Id,
            AgreementRef = AgreementRef,
            PreviousStatus = previous,
            NewStatus = newStatus,
            RenterId = RenterId,
        });
    }
}

/// <summary>
/// Agreement-extension purchase (not a wallet top-up). Settlement extends
/// Agreement.ExpiryAt and returns overdue agreements to active; payment failure
/// leaves expiry unchanged. Wallet balances live in enricher-ai-extension.
/// </summary>
public class RentalRecharge : OrgBranchEntityAudit
{
    public int Id { get; set; }

    [StringLength(20)]
    public string RechargeRef { get; set; } = null!;

    public int AgreementId { get; set; }
    public Guid RenterId { get; set; }

    public int Duration { get; set; }

    [StringLength(10)]
    public string DurationUnit { get; set; } = "days";

    public decimal Amount { get; set; }
    public DateTimeOffset PreviousExpiryAt { get; set; }
    public DateTimeOffset NewExpiryAt { get; set; }
    public bool UnblockedVehicle { get; set; }

    [StringLength(50)]
    public string? TransactionId { get; set; }

    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

    [ForeignKey("AgreementId")]
    public virtual RentalAgreement Agreement { get; set; } = null!;

    [ForeignKey("RenterId")]
    public virtual Rider Renter { get; set; } = null!;
}

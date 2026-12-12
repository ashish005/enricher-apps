using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities.Rental
{
    /// <summary>
    /// Rental agreement between renter and vehicle. Supports both rent and lease.
    /// Branch-level transaction entity.
    /// </summary>
    public class RentalAgreement : OrgBranchEntityAudit
    {
        public int Id { get; set; }

        /// <summary>Human-readable agreement reference (e.g., RA-2026-1001).</summary>
        [StringLength(20)]
        public string AgreementRef { get; set; } = null!;

        /// <summary>Type of agreement: Rent (short-term) or Lease (long-term).</summary>
        public AgreementType AgreementType { get; set; }

        /// <summary>Customer type.</summary>
        public CustomerType CustomerType { get; set; }

        public Guid RenterId { get; set; }
        public int RentalVehicleModelId { get; set; }
        public int? RentalPlanId { get; set; }

        /// <summary>Rental duration in days (for rent) or months (for lease).</summary>
        public int Duration { get; set; }

        /// <summary>Duration unit: "days" for rent, "months" for lease.</summary>
        [StringLength(10)]
        public string DurationUnit { get; set; } = "days";

        /// <summary>Rental/lease rate per period (INR).</summary>
        public decimal Rate { get; set; }

        /// <summary>Security deposit (INR).</summary>
        public decimal SecurityDeposit { get; set; }

        /// <summary>Total amount payable upfront (rate + deposit for rent, first installment + deposit for lease).</summary>
        public decimal TotalPayable { get; set; }

        /// <summary>Whether renter accepted terms and conditions.</summary>
        public bool TermsAccepted { get; set; }

        /// <summary>Payment status for initial payment.</summary>
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

        /// <summary>Transaction ID for initial payment.</summary>
        [StringLength(50)]
        public string? TransactionId { get; set; }

        /// <summary>Overall agreement status.</summary>
        public RentalStatus AgreementStatus { get; set; } = RentalStatus.Pending;

        /// <summary>Vehicle assigned to this agreement (null until allotted).</summary>
        public int? AllottedVehicleId { get; set; }

        /// <summary>Vehicle registration number at time of allotment.</summary>
        [StringLength(20)]
        public string? AllottedRegNumber { get; set; }

        /// <summary>Vehicle fleet code at time of allotment.</summary>
        [StringLength(20)]
        public string? AllottedFleetCode { get; set; }

        /// <summary>Driver assigned (for cab/taxi rentals). Null if self-drive.</summary>
        public Guid? AssignedDriverId { get; set; }

        /// <summary>Pickup location ID.</summary>
        public int? PickupLocationId { get; set; }

        /// <summary>Drop-off location ID (same as pickup for local rentals).</summary>
        public int? DropoffLocationId { get; set; }

        /// <summary>Pickup date/time.</summary>
        public DateTime? PickupAt { get; set; }

        /// <summary>Drop-off date/time.</summary>
        public DateTime? DropoffAt { get; set; }

        /// <summary>Agreement creation timestamp.</summary>
        public DateTime AgreementDate { get; set; }

        /// <summary>Rental/lease start timestamp.</summary>
        public DateTime? StartAt { get; set; }

        /// <summary>Rental/lease expiry timestamp.</summary>
        public DateTime? ExpiryAt { get; set; }

        /// <summary>Completion/cancellation timestamp.</summary>
        public DateTime? CompletedAt { get; set; }

        /// <summary>Allotment photos (JSON array of URLs).</summary>
        public string? AllotmentPhotos { get; set; }

        /// <summary>Condition notes at allotment.</summary>
        [StringLength(500)]
        public string? AllotmentCondition { get; set; }

        /// <summary>Exchange history (JSON array of vehicle exchanges).</summary>
        public string? ExchangeHistory { get; set; }

        /// <summary>Reminder timestamps sent (JSON object).</summary>
        public string? RemindersSent { get; set; }

        /// <summary>IoT events log (JSON array).</summary>
        public string? IotEvents { get; set; }

        /// <summary>Early termination details (JSON).</summary>
        public string? TerminationDetails { get; set; }

        /// <summary>Included mileage per period.</summary>
        public int? IncludedMileageKm { get; set; }

        /// <summary>Excess mileage charge per km.</summary>
        public decimal? ExcessMileageRate { get; set; }

        /// <summary>Total mileage used during agreement.</summary>
        public int? TotalMileageUsedKm { get; set; }

        /// <summary>Fuel level at pickup (percentage).</summary>
        public int? PickupFuelLevelPct { get; set; }

        /// <summary>Fuel level at drop-off (percentage).</summary>
        public int? DropoffFuelLevelPct { get; set; }

        // Navigation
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
    }

    /// <summary>
    /// Rental recharge/extension for active agreements.
    /// </summary>
    public class RentalRecharge : OrgBranchEntityAudit
    {
        public int Id { get; set; }

        [StringLength(20)]
        public string RechargeRef { get; set; } = null!;

        public int AgreementId { get; set; }
        public Guid RenterId { get; set; }

        /// <summary>Number of days/months to extend.</summary>
        public int Duration { get; set; }

        /// <summary>Duration unit.</summary>
        [StringLength(10)]
        public string DurationUnit { get; set; } = "days";

        /// <summary>Recharge amount (INR).</summary>
        public decimal Amount { get; set; }

        /// <summary>Previous expiry before recharge.</summary>
        public DateTime PreviousExpiryAt { get; set; }

        /// <summary>New expiry after recharge.</summary>
        public DateTime NewExpiryAt { get; set; }

        /// <summary>Whether this recharge unblocked the IoT device.</summary>
        public bool UnblockedVehicle { get; set; }

        [StringLength(50)]
        public string? TransactionId { get; set; }

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

        // Navigation
        [ForeignKey("AgreementId")]
        public virtual RentalAgreement Agreement { get; set; } = null!;

        [ForeignKey("RenterId")]
        public virtual Rider Renter { get; set; } = null!;
    }
}

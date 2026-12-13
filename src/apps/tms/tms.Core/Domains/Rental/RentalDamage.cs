using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities.Rental
{
    /// <summary>
    /// Damage record for a rental vehicle. Supports all vehicle types.
    /// </summary>
    public class RentalDamage : OrgBranchEntityAudit
    {
        public int Id { get; set; }

        [StringLength(20)]
        public string DamageRef { get; set; } = null!;

        public int AgreementId { get; set; }
        public Guid RenterId { get; set; }
        public int VehicleId { get; set; }

        /// <summary>Source of damage report (PICKUP, RETURN, INSPECTION, ACCIDENT, etc.).</summary>
        [StringLength(20)]
        public string Source { get; set; } = null!;

        /// <summary>Damage category (e.g., "Body Panel", "Engine", "Tire", "Interior").</summary>
        [StringLength(100)]
        public string Category { get; set; } = null!;

        /// <summary>Detailed description of the damage.</summary>
        [StringLength(1000)]
        public string Description { get; set; } = null!;

        /// <summary>Photo URLs of the damage (JSON array).</summary>
        public string? Photos { get; set; }

        /// <summary>Total damage amount assessed.</summary>
        public decimal DamageAmount { get; set; }

        /// <summary>Amount renter is required to pay.</summary>
        public decimal RecoveryAmount { get; set; }

        /// <summary>Amount already paid by renter.</summary>
        public decimal PaidAmount { get; set; }

        /// <summary>Outstanding balance.</summary>
        public decimal OutstandingAmount { get; set; }

        /// <summary>Settlement status.</summary>
        public DamageSettlement SettlementStatus { get; set; } = DamageSettlement.Pending;

        /// <summary>Staff member who authorized the damage.</summary>
        [StringLength(100)]
        public string? AuthorizedBy { get; set; }

        /// <summary>Admin notes about the damage/settlement.</summary>
        [StringLength(1000)]
        public string? AdminNotes { get; set; }

        /// <summary>Originating inspection when damage was found via inspection flow.</summary>
        public int? InspectionId { get; set; }

        public DateTimeOffset? SettledAt { get; set; }

        // Navigation
        [ForeignKey("AgreementId")]
        public virtual RentalAgreement Agreement { get; set; } = null!;

        [ForeignKey("RenterId")]
        public virtual Rider Renter { get; set; } = null!;

        [ForeignKey("VehicleId")]
        public virtual RentalVehicle Vehicle { get; set; } = null!;

        public virtual ICollection<RentalPayment> Payments { get; set; } = new List<RentalPayment>();
    }
}

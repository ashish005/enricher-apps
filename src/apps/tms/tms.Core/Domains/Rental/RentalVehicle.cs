using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities.Rental
{
    /// <summary>
    /// Physical vehicle in the rental fleet. Branch-level entity.
    /// References base Vehicle and RentalVehicleModel.
    /// </summary>
    public class RentalVehicle : OrgBranchEntityAudit
    {
        public int Id { get; set; }

        /// <summary>Reference to base vehicle entity (registration, insurance, etc.).</summary>
        public int? VehicleId { get; set; }

        /// <summary>Reference to rental model catalog.</summary>
        public int RentalVehicleModelId { get; set; }

        /// <summary>Service location where vehicle is based.</summary>
        public int ServiceLocationId { get; set; }

        /// <summary>Internal fleet code (e.g., FLT-001, DMS-HS-401).</summary>
        [StringLength(20)]
        public string FleetCode { get; set; } = null!;

        /// <summary>License plate registration number.</summary>
        [StringLength(20)]
        public string RegistrationNumber { get; set; } = null!;

        /// <summary>Current odometer reading (km).</summary>
        public int OdometerKm { get; set; }

        /// <summary>Battery health percentage (0-100) for EVs. Null for non-EV.</summary>
        public int? BatteryHealthPct { get; set; }

        /// <summary>Fuel level percentage (0-100) for fuel vehicles.</summary>
        public int? FuelLevelPct { get; set; }

        /// <summary>IoT device identifier for remote lock/unlock.</summary>
        [StringLength(50)]
        public string? IotDeviceId { get; set; }

        /// <summary>Current IoT state (locked/unlocked/offline).</summary>
        public IotState IotState { get; set; } = IotState.Locked;

        /// <summary>Fleet availability status.</summary>
        public FleetStatus FleetStatus { get; set; } = FleetStatus.Available;

        /// <summary>Condition notes from last inspection/allotment.</summary>
        [StringLength(500)]
        public string? ConditionNotes { get; set; }

        /// <summary>Photo URLs (JSON array).</summary>
        public string? Photos { get; set; }

        /// <summary>Currently assigned renter (null if available).</summary>
        public Guid? AssignedRenterId { get; set; }

        /// <summary>Active agreement ID if currently rented.</summary>
        public int? ActiveAgreementId { get; set; }

        /// <summary>Last maintenance date.</summary>
        public DateTime? LastMaintenanceDate { get; set; }

        /// <summary>Next scheduled maintenance date.</summary>
        public DateTime? NextMaintenanceDate { get; set; }

        /// <summary>Insurance expiry date.</summary>
        public DateTime? InsuranceExpiryDate { get; set; }

        /// <summary>Registration expiry date.</summary>
        public DateTime? RegistrationExpiryDate { get; set; }

        /// <summary>Permit expiry date (for commercial vehicles).</summary>
        public DateTime? PermitExpiryDate { get; set; }

        // Navigation
        [ForeignKey("VehicleId")]
        public virtual Vehicle? BaseVehicle { get; set; }

        [ForeignKey("RentalVehicleModelId")]
        public virtual RentalVehicleModel Model { get; set; } = null!;

        [ForeignKey("ServiceLocationId")]
        public virtual ServiceLocation Location { get; set; } = null!;

        [ForeignKey("AssignedRenterId")]
        public virtual Rider? AssignedRenter { get; set; }

        [ForeignKey("ActiveAgreementId")]
        public virtual RentalAgreement? ActiveAgreement { get; set; }

        public virtual ICollection<RentalAgreement> AgreementHistory { get; set; } = new List<RentalAgreement>();
        public virtual ICollection<RentalDamage> DamageRecords { get; set; } = new List<RentalDamage>();
    }
}

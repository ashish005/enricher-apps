using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities.Rental
{
    /// <summary>
    /// Rental-specific vehicle model catalog. Wraps base VehicleModel with rental pricing.
    /// Supports all vehicle types: EV, bike, car, cab, truck, etc.
    /// </summary>
    public class RentalVehicleModel : OrgEntityAudit
    {
        public int Id { get; set; }

        /// <summary>Reference to base vehicle model (make/model specs).</summary>
        public int VehicleModelId { get; set; }

        /// <summary>Display name for rental catalog (e.g., "Maruti Alto 800", "Honda Activa 6G").</summary>
        [StringLength(100)]
        public string RentalName { get; set; } = null!;

        /// <summary>Vehicle category for rental.</summary>
        public VehicleCategory Category { get; set; }

        /// <summary>Default security deposit (INR). Can be overridden per plan.</summary>
        public decimal DefaultSecurityDeposit { get; set; }

        /// <summary>Number of seats (for cars/cabs).</summary>
        public int? Seats { get; set; }

        /// <summary>Fuel type or EV indication (e.g., "Petrol", "Diesel", "Electric", "CNG").</summary>
        [StringLength(50)]
        public string? FuelType { get; set; }

        /// <summary>Transmission type (Manual/Automatic).</summary>
        [StringLength(20)]
        public string? Transmission { get; set; }

        /// <summary>AC or non-AC.</summary>
        public bool HasAc { get; set; }

        /// <summary>Whether vehicle has IoT/GPS tracking.</summary>
        public bool HasIot { get; set; }

        /// <summary>Whether vehicle requires driver (for cab/taxi).</summary>
        public bool RequiresDriver { get; set; }

        /// <summary>Maximum luggage capacity.</summary>
        public int? LuggageCapacity { get; set; }

        /// <summary>Image URL for catalog display.</summary>
        [StringLength(500)]
        public string? ImageUrl { get; set; }

        /// <summary>Additional features (JSON array or comma-separated).</summary>
        [StringLength(500)]
        public string? Features { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation
        [ForeignKey("VehicleModelId")]
        public virtual VehicleModel BaseModel { get; set; } = null!;

        public virtual ICollection<RentalPlan> Plans { get; set; } = new List<RentalPlan>();
        public virtual ICollection<RentalVehicle> Vehicles { get; set; } = new List<RentalVehicle>();
        public virtual ICollection<RentalAgreement> Agreements { get; set; } = new List<RentalAgreement>();
    }
}

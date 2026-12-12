using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities.Rental
{
    /// <summary>
    /// Rental pricing plan for a vehicle model.
    /// Supports daily, weekly, monthly, and lease terms.
    /// </summary>
    public class RentalPlan : OrgEntityAudit
    {
        public int Id { get; set; }

        public int VehicleModelId { get; set; }

        /// <summary>Plan type (Daily, Weekly, Monthly, Lease, etc.).</summary>
        public RentalPlanType PlanType { get; set; }

        /// <summary>Duration in days (for daily/weekly plans) or months (for lease).</summary>
        public int Duration { get; set; }

        /// <summary>Rental rate per period (INR).</summary>
        public decimal Rate { get; set; }

        /// <summary>Security deposit required (INR).</summary>
        public decimal SecurityDeposit { get; set; }

        /// <summary>Included mileage per period (km). Null = unlimited.</summary>
        public int? IncludedMileageKm { get; set; }

        /// <summary>Excess mileage charge per km (INR).</summary>
        public decimal? ExcessMileageRate { get; set; }

        /// <summary>Whether driver is included (for cab/taxi).</summary>
        public bool IncludesDriver { get; set; }

        /// <summary>Whether fuel is included.</summary>
        public bool IncludesFuel { get; set; }

        /// <summary>Whether maintenance is included.</summary>
        public bool IncludesMaintenance { get; set; }

        /// <summary>Whether insurance is included.</summary>
        public bool IncludesInsurance { get; set; }

        /// <summary>Early termination fee percentage.</summary>
        public decimal? EarlyTerminationFeePct { get; set; }

        /// <summary>Maximum lease term in months (for lease plans).</summary>
        public int? MaxLeaseMonths { get; set; }

        /// <summary>Minimum lease term in months (for lease plans).</summary>
        public int? MinLeaseMonths { get; set; }

        public bool IsActive { get; set; } = true;
        public int SortOrder { get; set; }

        // Navigation
        [ForeignKey("VehicleModelId")]
        public virtual VehicleModel VehicleModel { get; set; } = null!;

        public virtual ICollection<RentalAgreement> Agreements { get; set; } = new List<RentalAgreement>();
    }
}

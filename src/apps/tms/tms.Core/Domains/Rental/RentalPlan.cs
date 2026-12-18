using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;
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

        [StringLength(50)] public string? Code { get; set; }

        public int VehicleModelId { get; set; }

        /// <summary>Plan type (Daily, Weekly, Monthly, Lease, etc.).</summary>
        public RentalPlanType PlanType { get; set; }

        /// <summary>Duration in days (for daily/weekly plans) or months (for lease).</summary>
        public int Duration { get; set; }

        /// <summary>Rental rate per period.</summary>
        public decimal Rate { get; set; }

        /// <summary>Security deposit required.</summary>
        public decimal SecurityDeposit { get; set; }

        /// <summary>Included mileage per period (km). Null = unlimited.</summary>
        public int? IncludedMileageKm { get; set; }

        /// <summary>Excess mileage charge per km.</summary>
        public decimal? ExcessMileageRate { get; set; }

        /// <summary>Whether driver is included (for cab/taxi).</summary>
        public bool IncludesDriver { get; set; }

        /// <summary>Whether fuel is included.</summary>
        public bool EnergyIncluded { get; set; }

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

        /// <summary>ISO-4217 currency of plan amounts (snapshot from creator branch country seed).</summary>
        [StringLength(3)]
        public string CurrencyCode { get; set; } = null!;

        /// <summary>Overdue late-fee rate per calendar day, in CurrencyCode. Default 0 = no accrual.</summary>
        public decimal LateFeeRatePerDay { get; set; }

        /// <summary>Grace calendar days after expiry before accrual starts. Default 0.</summary>
        public int LateFeeGraceDays { get; set; }

        /// <summary>Maximum total late fee per agreement; null = uncapped.</summary>
        public decimal? LateFeeCapAmount { get; set; }

        /// <summary>Lease installment generation mode for agreements on this plan.</summary>
        public InstallmentGenerationMode InstallmentGenerationMode { get; set; } = InstallmentGenerationMode.Rolling;
        public int SortOrder { get; set; }

        // Navigation
        [ForeignKey("VehicleModelId")]
        public virtual VehicleModel VehicleModel { get; set; } = null!;

        public virtual ICollection<RentalAgreement> Agreements { get; set; } = new List<RentalAgreement>();
    }
}

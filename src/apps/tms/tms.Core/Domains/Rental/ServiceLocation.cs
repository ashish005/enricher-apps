using System;
using System.ComponentModel.DataAnnotations;
using Shared.Core;

namespace TMS.DomainEntities.Rental
{
    /// <summary>
    /// Service location/hub for vehicle rentals (e.g., Koramangala, Indiranagar, Airport).
    /// Org-level master data shared across branches.
    /// </summary>
    public class ServiceLocation : OrgEntityAudit
    {
        public int Id { get; set; }

        [StringLength(50)] public string? Code { get; set; }

        [StringLength(100)]
        public string Name { get; set; } = null!;

        [StringLength(200)]
        public string Address { get; set; } = null!;

        [StringLength(100)]
        public string City { get; set; } = null!;

        [StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        /// <summary>GPS coordinates for pickup/drop-off.</summary>
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        /// <summary>Branch (zone anchor) owning this location. Required on all rows;
        /// riders derive org/branch/country/timezone from the branch reference row.</summary>
        public Guid OrgBranchId { get; set; }

        /// <summary>Operating hours (JSON or text).</summary>
        [StringLength(200)]
        public string? OperatingHours { get; set; }
    }
}

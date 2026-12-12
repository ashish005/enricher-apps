using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace TMS.DomainEntities
{
    public class RideBooking: OrgEntityAudit
    {
        public int Id { get; set; }
        public Guid RiderId { get; set; }
        public int? ParentId { get; set; }
        public int BookingTypeId { get; set; }
        public int VehicleTrackerId { get; set; }
        public DateTime BookingDate { get; set; }
        public DateTime TravelDateFrom { get; set; }
        public DateTime TravelDateTo { get; set; }
        public string LocationFrom { get; set; } = null!;
        public string LocationTo { get; set; } = null!;
        public double TravelDistance { get; set; }
        public bool IncludeRoundTrip { get; set; }
        public virtual Rider Rider { get; set; } = null!;
        public virtual RideBooking Parent { get; set; } = null!;
        public virtual RideBookingType BookingType { get; set; } = null!;
        public virtual VehicleTracker VehicleTracker { get; set; } = null!;
        public virtual ICollection<RideBooking> RideShare { get; set; } = new List<RideBooking>();
   }
}

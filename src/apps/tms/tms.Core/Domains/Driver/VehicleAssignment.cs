using Shared.Core.Domains;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TMS.DomainEntities
{
    public class VehicleAssignment: OrgEntityAudit
    {
        public int Id { get; set; } 
        public int VehicleId { get; set; }
        public Guid DriverId { get; set; }
        public bool IsDirectRider { get; set; }
        public bool HasRideProvider { get; set; }
        public int TransportShiftId { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidTill { get; set; }
        public virtual Driver Driver { get; set; } = null!;
        public virtual Vehicle Vehicle { get; set; } = null!;
        public virtual TransportShift TransportShift { get; set; } = null!;
   }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace TMS.DomainEntities
{
    public class VehicleContractor: OrgEntityAudit
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public virtual User User { get; set; } = null!;
        public virtual ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
   }
}

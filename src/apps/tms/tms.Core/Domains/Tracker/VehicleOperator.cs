using Shared.Core.Domains;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TMS.DomainEntities
{
    public class VehicleOperator: OrgEntityAudit
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public int OpearatorId { get; set; }
        public DateOnly ValidFrom { get; set; }
        public DateOnly ValidTill { get; set; }
        public virtual RideServiceProvider Opearator {get; set; }
        public virtual Vehicle Vehicle {get; set; }
   }
}
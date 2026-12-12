using Shared.Core.Domains;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TMS.Enums;

namespace TMS.DomainEntities
{
    public class VehiclePayoutPlan: OrgEntityAudit
    {
        public int Id { get; set; }  
        [StringLength(100)]
        public string Name { get; set; } = null!;
        public List<VehiclePayoutPlanHead> PlanHeads { get; set; } = new List<VehiclePayoutPlanHead>();
   }
}

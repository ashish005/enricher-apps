using Shared.Core.Domains;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Enums;
using TMS.Enums;

namespace TMS.DomainEntities
{
    public class DriverPayoutPlan: OrgEntityAudit
    {
        public int Id { get; set; }  
        [StringLength(100)]
        public string Name { get; set; } = null!;
        public bool IsDefault { get; set; }
        public int? PayoutDay { get; set; } // For Monthly
        public int? WeekDay { get; set; } // For Monthly
        public PayoutFrequencyEnum PayoutFrequency { get; set; }
        public List<DriverPayoutPlanHead> PlanHeads { get; set; } = new List<DriverPayoutPlanHead>();
   }
}

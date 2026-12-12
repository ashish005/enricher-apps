using Shared.Core.Domains;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

using Shared.Core.Enums;
using TMS.Enums;

namespace TMS.DomainEntities
{
    public class VehiclePayoutPlanHead: OrgEntityAudit
    {
        //Definitive Fuel, food, maintaince
        public int Id { get; set; } 
        public int PlanId { get; set; }
        public int HeadId { get; set; }
        public decimal Amount { get; set; }
        public PayoutBasisEnum BasedOn { get; set; }
        public PayoutFrequencyEnum Frequency { get; set; }
        public virtual VehiclePayoutPlan Plan { get; set; } = null!;
        public virtual VehiclePayoutHead Head { get; set; } = null!;
   }
}
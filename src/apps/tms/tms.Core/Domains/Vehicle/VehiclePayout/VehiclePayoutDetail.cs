using Shared.Core.Domains;
using Shared.Core.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TMS.DomainEntities
{
    public class VehiclePayoutDetail : OrgEntityAudit
    {
        //Definitive Petrol, Diesal,  CNG & Petrol, EV & Petrol
        public int Id { get; set; }
        public int PayoutId { get; set; }
        public int PayoutHeadId { get; set; }
        public decimal DueAmount { get; set; }
        public decimal TaxDeduction { get; set; }
        public decimal NetAmount { get; set; }
        [StringLength(300)]
        public string? Remark { get; set; }
        public virtual VehiclePayout Payout { get; set; } = null!;
        public virtual VehiclePayoutHead PayoutHead { get; set; } = null!;
    }
}
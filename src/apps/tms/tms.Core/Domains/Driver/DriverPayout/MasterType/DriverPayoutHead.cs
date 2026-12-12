using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace TMS.DomainEntities
{
    public class DriverPayoutHead: OrgEntityAudit
    {
        //Food, Salary, Incentive, Dressup
        public int Id { get; set; }  
        [StringLength(100)]
        public string Name { get; set; } = null!;
        // Expense Head
        public Guid AccountId { get; set; }
        public virtual Account Account { get; set; } = null!;
   }
}
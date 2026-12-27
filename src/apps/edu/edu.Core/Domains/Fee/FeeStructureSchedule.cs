using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;
using IMS.Enums;
namespace Edu.CoreEntities
{
    public class FeeStructureSchedule : OrgBranchEntityAudit
    {
        public int Id { get; set; }
        public int FeePlanId { get; set; }
        public int FeeStructureId { get; set; }
        public decimal Amount { get; set; }
        public decimal TaxAmount { get; set; }
        public DateOnly SchDate { get; set; }
        public virtual FeeStructure FeeStructure { get; set; } = null!;
        public virtual FeePlan FeePlan { get; set; } = null!;
    }
}

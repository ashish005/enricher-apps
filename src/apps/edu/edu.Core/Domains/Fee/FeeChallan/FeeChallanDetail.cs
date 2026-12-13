using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Shared.Core.Domains;
using IMS.Services;
namespace IMS.CoreEntities
{
    public class FeeChallanDetail : OrgEntityAudit
    {
        public int Id { get; set; }
        public int ChallanId { get; set; }
        public int FeeStructureId { get; set; }
        public decimal Amount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal Concession { get; set; }
        public decimal Paid { get; set; }
        public DateOnly SchDate { get; set; }//DateOnly

        public virtual FeeChallan Challan { get; set; } = null!;
        public virtual FeeStructure FeeStructure { get; set; } = null!;
    }
}
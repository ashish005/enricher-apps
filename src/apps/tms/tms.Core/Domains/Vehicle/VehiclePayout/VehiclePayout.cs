using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using Shared.Core.Enums;

namespace TMS.DomainEntities
{
    public class VehiclePayout : OrgEntityAudit
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        // [ForeignKey("Payslip")]
        // public int? PayslipId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public DateTime DueDate { get; set; }
        public decimal OtherDeduction { get; set; }
        public decimal OtherPayble { get; set; }
        public DateTime? PaidDate { get; set; }

        [StringLength(300)]
        public string? Remark { get; set; }
        public virtual Vehicle Vehicle { get; set; } = null!;
        //public virtual Journal Payslip {get; set; } = null!;
        public virtual ICollection<VehiclePayoutDetail> PayoutDetails { get; set; } = new List<VehiclePayoutDetail>();
        public virtual ICollection<ContractorPayment> Payments { get; set; } = new List<ContractorPayment>();
        public decimal NetPaidAmount() => Payments?.Where(r => r.IsActive).Sum(r => r.Payment?.NetAmount ?? 0m) ?? 0m;
        public decimal NetDueAmount() => PayoutDetails?.Where(r => r.IsActive).Sum(r => r.DueAmount) ?? 0m;
        public string InvoiceStatus(decimal DueAmount)
        {
            string status = string.Empty;
            if (DueAmount == 0) { status = "settled"; }
            else if (DueAmount < 0) { status = "extra"; }
            else if (DueAmount > 0) { status = "manage"; }
            return status;
        }
    }
}

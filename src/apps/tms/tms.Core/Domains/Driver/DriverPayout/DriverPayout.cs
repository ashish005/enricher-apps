using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using Shared.Core.Enums;
namespace TMS.DomainEntities
{
    public class DriverPayout : OrgEntityAudit
    {
        public int Id { get; set; }
        [ForeignKey("Payslip")]
        public int? PayslipId { get; set; }
        public Guid DriverId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal OtherDeduction { get; set; }
        public decimal OtherPayble { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? PaidDate { get; set; }
        [StringLength(300)]
        public string? Remark { get; set; }
        public virtual Driver Driver { get; set; } = null!;
        public virtual ICollection<DriverPayoutDetail> PayoutDetails { get; set; } = new List<DriverPayoutDetail>();
        public virtual ICollection<DriverPayoutPayment> Payments { get; set; } = new List<DriverPayoutPayment>();

        public virtual Journal Payslip { get; set; } = null!;
        public decimal NetPaidAmount() => Payments?.Where(r => r.IsActive).Sum(r => r.Payment?.NetAmount ?? 0m) ?? 0m;
        public decimal NetDueAmount() => PayoutDetails?.Where(r => r.IsActive).Sum(r => r.NetAmount) ?? 0m;
    }
}

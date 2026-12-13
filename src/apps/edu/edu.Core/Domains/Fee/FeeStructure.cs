using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core.Domains;
using IMS.Enums;
namespace IMS.CoreEntities
{
    public class FeeStructure : OrgEntityAudit
    {
        public int Id { get; set; }
        [ForeignKey("FeePlan")]
        public int FeePlanId { get; set; }
        [ForeignKey("FeeType")]
        public int FeeTypeId { get; set; }
        public decimal Amount { get; set; }
        public decimal TaxAmount { get; set; }
        public int? SortOrder { get; set; }
        public int FrequencyTypeId { get; set; }
        public DepositDurationTypeEnum? DepositDurationType { get; set; }
        //public int OrgTaskId {get; set;}
        // [ForeignKey("OrgTaskSchedule")]
        // public int? OrgTaskScheduleId {get; set;}
        public bool? IsDemo { get; set; }
        [ForeignKey("VoucherType")]
        public int? VoucherTypeId { get; set; }
        [ForeignKey("VoucherConfig")]
        public int? VoucherConfigId { get; set; }
        public int? DefaultDay { get; set; }
        public int? DefaultMonth { get; set; }
        //public virtual OrgTask OrgTask {get; set;}
        // public virtual OrgTaskSchedule OrgTaskSchedule {get; set;}
        public virtual FeePlan FeePlan { get; set; } = null!;
        public FeeType FeeType { get; set; } = null!;
        public virtual VoucherType VoucherType { get; set; } = null!;
        public virtual VoucherConfig VoucherConfig { get; set; } = null!;
        public FrequencyType FrequencyType { get; set; } = null!;
        public ICollection<FeeStructureSchedule> Schedules { get; set; } = [];
        // public List<FeeChallanDetail> Details {get; set;}
        // public bool IsFrozen {
        //     get { return Details.Any(); }  // && Details.Any(r => FeePlan.OrgSession.StartDate.Date > r.SchDate)
        // }
    }
}

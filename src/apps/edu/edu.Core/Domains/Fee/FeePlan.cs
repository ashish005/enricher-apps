using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Shared.Core.Domains;
using IMS.Services;
using IMS.Enums;

namespace IMS.CoreEntities
{
    public class FeePlan : OrgBranchEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int OrgSessionId { get; set; }
        public int StudyModeTypeId { get; set; }
        public int LevelTypeId { get; set; }
        public int? CourseId { get; set; }
        public int? CourseSectionId { get; set; }

        public int? VoucherTypeId { get; set; }
        public int? VoucherConfigId { get; set; }
        //public int? PenaltyTypeId {get; set;}
        public bool? IsDemo { get; set; }

        public virtual Course Course { get; set; } = null!;
        public virtual CourseSection CourseSection { get; set; } = null!;
        public virtual VoucherType VoucherType { get; set; } = null!;
        public virtual VoucherConfig VoucherConfig { get; set; } = null!;
        public virtual StudyModeType StudyModeType { get; set; } = null!;
        public virtual StudyLevelType LevelType { get; set; } = null!;
        public virtual OrgSession OrgSession { get; set; } = null!;
        //public virtual FeePenalityType PenaltyType { get; set; }
        public ICollection<FeeStructure> FeeStructureList { get; set; } = [];
        public ICollection<FeeStructureSchedule> Schedules { get; set; } = [];
        public FeeSummaryInfo GetSummary() => Schedules.AsQueryable().GetSummary();
        public IEnumerable<dynamic> GetFeeTypeWiseSummary
        {
            get { return Schedules.AsQueryable().GetFeeTypeWiseSummaryBreakup(); }
            // get { 
            //     if (Schedules == null) return Enumerable.Empty<dynamic>();
            //     return Schedules.AsQueryable().GetFeeTypeWiseSummaryBreakup(); 
            // } 
        }
        public IEnumerable<dynamic> GetMonthYearWiseSummary
        {
            get
            {
                //if (Schedules == null) return Enumerable.Empty<dynamic>();
                return Schedules.AsQueryable().GetYearMonthWiseSummaryBreakup();
            }
        }

        public IEnumerable<dynamic> GetFeeStructureWiseSummary
        {
            get
            {
                return FeeStructureList
                .Select(feeStr => new
                {
                    FeeTypeId = feeStr.FeeTypeId,
                    Name = feeStr.FeeType?.Name,
                    Amount = feeStr.Amount,
                    TaxAmount = feeStr.TaxAmount,
                    //FineAmountPerDay = feeStr.FineAmountPerDay,

                    //SortOrder = feeStr.SortOrder,
                    //OrgTaskId = feeStr.OrgTaskId,
                    FrequencyTypeId = feeStr.FrequencyTypeId,
                    DepositDurationType = feeStr.DepositDurationType,
                    DefaultDay = feeStr.DefaultDay,
                    DefaultMonth = feeStr.DefaultMonth,

                    VoucherConfigId = feeStr.VoucherConfigId,
                    VoucherTypeId = feeStr.VoucherTypeId,
                    ScheduledInfo = feeStr.Schedules.Where(r => r.IsActive && r.IsDeleted != true).Select(r => new
                    {
                        SchDate = r.SchDate.ToString("MMM yyyy"),
                        Amount = r.Amount,
                        TaxAmount = r.TaxAmount,
                        //FineAmountPerDay = FineAmountPerDay
                    }),
                    TotalAmount = feeStr.Schedules.Where(r => r.IsActive && r.IsDeleted != true).Sum(r => r.Amount),
                    TotalTaxAmount = feeStr.Schedules.Where(r => r.IsActive && r.IsDeleted != true).Sum(r => r.TaxAmount)
                });
            }
        }
    }
}

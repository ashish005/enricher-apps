using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Shared.Core.Domains;
using IMS.Services;
using IMS.Enums;
namespace IMS.CoreEntities
{
    public class FeeChallan : OrgEntityAudit
    {
        public int Id { get; set; }
        public string ChallanNo { get; set; } = null!;
        public Guid StudentBatchId { get; set; }
        public int? SalesVoucherId { get; set; }
        public DateTime DueDate { get; set; }//LastDayOfDueDate
        public decimal TotalFee { get; set; } // The total fee for the challan details. => Amount + tax amount - Concession
        public StudentBatch StudentBatch { get; set; } = null!;
        public Sale SalesVoucher { get; set; } = null!;

        public virtual ICollection<FeeChallanDetail> Details { get; set; } = new List<FeeChallanDetail>();
        public virtual ICollection<FeeChallanReceipt> ChallanReceipts { get; set; } = new List<FeeChallanReceipt>();
        // public ChallanBreakupSummary GetChallanSummary() 
        // {
        //     return new ChallanBreakupSummary(){
        //         DueMonth = DueDate.Month,
        //         DueYear = DueDate.Year,

        //         TotalFee = TotalFee,
        //         MonthPayAmount = MonthPayAmount,

        //         PaidTillDate = PaidTillDate(),
        //         Paid = Paid(),
        //         DueAmount = DueFee()
        //     };
        // }
        // Calculates the total PaidTillDate (sum of Paid amounts from FeeChallanDetails)
        public decimal PaidTillDate
        {
            get
            {
                return Details.Sum(detail => detail.Paid);
            }
        }
        // public decimal PaidTillDate() {
        //     if(DueDate <= DateTime.UtcNow) {
        //         return ChallanReceipts?.Sum(r => r.Paid.Value) ?? 0m;
        //     }
        //     return 0;
        // }
        // private decimal PaidTillMonthYear(int schMonth, int schYear) => ChallanReceipts?
        //     .Where(e => e.Paid.HasValue && DateTime.MinValue != e.Receipt.VoucherDate && 
        //         schMonth.Equals(e.Receipt.VoucherDate.Month) && 
        //         schYear.Equals(e.Receipt.VoucherDate.Year)
        //     ).Sum(r => r.Paid.Value) ?? 0m;

        //public decimal Balance() => (Paid() < DueFee()) ?  Math.Abs(Paid() - DueFee()): 0;
        public decimal Paid() => ChallanReceipts?.Sum(r => r.Paid ?? 0m) ?? 0m;
        public decimal DueFee() => ChallanReceipts?.Where(r => r.IsActive).Sum(r => r.DueAmount) ?? 0m;
        // private DateTime LastDayOfCurrentMonth { 
        //     get { 
        //         DateTime dt = DateTime.UtcNow;
        //         return new DateTime(dt.Year, dt.Month, DateTime.DaysInMonth(dt.Year, dt.Month));
        //     } 
        // }
        // private DateTime LastDayOfDueDate { 
        //     get { return new DateTime(DueDate.Year, DueDate.Month, DateTime.DaysInMonth(DueDate.Year, DueDate.Month)); } 
        // }
        // public decimal PaidTillDate { get { return (LastDayOfDueDate <= LastDayOfCurrentMonth) ? TotalFee : 0; } }
        // //public decimal DueFee { get { return TillDateFee - PaidTillMonthYear(DueDate.Year, DueDate.Month); } }
        // public decimal Advance { get { return Paid - PaidTillMonthYear(DueDate.Year, DueDate.Month); } }
        public decimal MonthPayAmount
        {
            get
            {
                return (DueDate <= DateTime.UtcNow) ? TotalFee : 0;
            }
        }
        public FeeVoucherResponse GetFeeVoucherResponse()
        {
            return new FeeVoucherResponse
            {
                StudentBatchId = StudentBatchId,
                OrgSessionId = StudentBatch.OrgBatch.OrgSessionId,
                StudentUserId = StudentBatch.Student.UserId,
                StudentId = StudentBatch.StudentId,

                RegistrationNo = StudentBatch.Student.RegistrationNo,
                Student = StudentBatch.Student.Name,
                StudentAccountId = StudentBatch.Student.User.AccountId,
                StudentAccountGroupId = StudentBatch.Student.User.Account?.AccountGroupId ?? 0,
                Course = StudentBatch.Course.Name,
                CourseSection = StudentBatch.CourseSection.Name,

                // Summary = GetChallanSummary(),
                // DueDate = DueDate,
                // SalesVoucherId = SalesVoucherId,
                // VoucherNo = SalesVoucher?.VoucherNo,
                // VoucherDate = SalesVoucher?.VoucherDate,
                // VoucherTypeId = SalesVoucher?.VoucherTypeId,
                PartyAccountTransactionId = SalesVoucher?.PrimaryAccountTransaction()?.Id
            };
        }
        // public FeeVoucherInfo GetFeeVoucherInfo()
        // {
        //     return new FeeVoucherInfo {
        //         StudentBatchId = StudentBatchId,
        //         StudentUserId = StudentBatch.Student.UserId,
        //         StudentId = StudentBatch.StudentId,
        //         RegistrationNo = StudentBatch.Student.RegistrationNo,
        //         Student = StudentBatch.Student.Name,
        //         StudentAccountId = StudentBatch.Student.User.AccountId,
        //         StudentAccountGroupId = StudentBatch.Student.User.Account.AccountGroupId,

        //         Course = StudentBatch.Course.Name,
        //         CourseSection = StudentBatch.CourseSection.Name,

        //         //Summary = GetChallanSummary(),
        //         PartyAccountTransactionId = SalesVoucher?.PrimaryAccountTransaction().Id
        //     };
        // }
    }
}

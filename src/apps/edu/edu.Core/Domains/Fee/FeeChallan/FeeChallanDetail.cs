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

        public FeeVoucherDetail GetFeeVoucherDetail()
        {
            return new FeeVoucherDetail()
            {
                FeeChallanDetailId = Id,
                FeeChallanId = ChallanId,
                //SalesVoucherId = SalesVoucherId,
                VoucherNo = Challan?.SalesVoucher?.VoucherNo,
                VoucherDate = Challan?.SalesVoucher?.VoucherDate,
                VoucherTypeId = Challan?.SalesVoucher?.VoucherTypeId,
                //HeadAccountTransactionId = Challan?.SalesVoucher?.TransactionId,
                PartyAccountTransactionId = Challan?.SalesVoucher?.PrimaryAccountTransaction()?.Id,

                HeadAccountId = FeeStructure.FeeType.AccountId,
                HeadAccountGroupId = FeeStructure.FeeType.Account.AccountGroupId,
                FeeHead = FeeStructure.FeeType.Name,
                //Frequency = StructureSchedule.FeeStructure.OrgTaskSchedule.FrequencyType.Name,
                FeeStructureId = FeeStructureId,

                DueStatus = null,
                OverDue = null,
                AccountId = null,

                DueDate = SchDate,
                Summary = new ChallanBreakupSummary()
                {
                    DueMonth = SchDate.Month,
                    DueYear = SchDate.Year,
                    TotalFee = Amount + TaxAmount - Concession,
                    Paid = Paid
                }
            };
        }
    }
}
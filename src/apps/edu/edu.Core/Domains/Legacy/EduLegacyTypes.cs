using System;
using System.Collections.Generic;
using System.Linq;
using IMS.Enums;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    // ---- Legacy BAS master/identity types referenced by edu domain navigations ----
    // (Accounting/user masters belong to enricher-ai-extension long-term; these carry
    // only the keys/names edu navigations need today.)

    public class UserGenderType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    public class UserMaritalStatusType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    public class BloodGroup : OrgEntityAudit
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    public class UserReservationCategoryType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    public class FrequencyType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    public class TaxMapper : OrgEntityAudit
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    public class VoucherType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    public class VoucherConfig : OrgEntityAudit
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    public class OrgTask : OrgEntityAudit
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    public class Account : OrgEntityAudit
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public int AccountGroupId { get; set; }
    }

    public class User : OrgEntityAudit
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public Guid AccountId { get; set; }
        public virtual Account? Account { get; set; }
    }

    public class Employee : OrgEntityAudit
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
    }

    public class ProfileDocument : OrgEntityAudit
    {
        public Guid Id { get; set; }
        public string? FileUrl { get; set; }
        public string? FileName { get; set; }
    }

    public class AccountTransaction : OrgEntityAudit
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
    }

    public class Receipt : OrgEntityAudit
    {
        public int Id { get; set; }
        public string? VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public int VoucherTypeId { get; set; }
    }

    public class Sale : OrgEntityAudit
    {
        public int Id { get; set; }
        public string? VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public int VoucherTypeId { get; set; }
        public virtual ICollection<AccountTransaction> AccountTransactions { get; set; } = new List<AccountTransaction>();

        /// <summary>Latest account transaction on this sale voucher; null when none exists (never fabricated).</summary>
        public AccountTransaction? PrimaryAccountTransaction()
            => AccountTransactions?.OrderByDescending(t => t.Id).FirstOrDefault();
    }

    // ---- Fee voucher DTOs (shapes consumed by FeeChallan/FeeChallanDetail builders) ----

    public class FeeSummaryInfo
    {
        public decimal TotalAmount { get; set; }
        public decimal TotalTaxAmount { get; set; }
        public decimal NetPayAmount { get; set; }
    }

    public class ChallanBreakupSummary
    {
        public int DueMonth { get; set; }
        public int DueYear { get; set; }
        public decimal TotalFee { get; set; }
        public decimal Paid { get; set; }
    }

    public class FeeVoucherResponse
    {
        public Guid StudentBatchId { get; set; }
        public int OrgSessionId { get; set; }
        public Guid StudentUserId { get; set; }
        public Guid StudentId { get; set; }
        public string? RegistrationNo { get; set; }
        public string? Student { get; set; }
        public Guid StudentAccountId { get; set; }
        public int StudentAccountGroupId { get; set; }
        public string? Course { get; set; }
        public string? CourseSection { get; set; }
        public int? PartyAccountTransactionId { get; set; }
    }

    public class FeeVoucherDetail
    {
        public int FeeChallanDetailId { get; set; }
        public int FeeChallanId { get; set; }
        public string? VoucherNo { get; set; }
        public DateTime? VoucherDate { get; set; }
        public int? VoucherTypeId { get; set; }
        public int? PartyAccountTransactionId { get; set; }
        public Guid HeadAccountId { get; set; }
        public int HeadAccountGroupId { get; set; }
        public string? FeeHead { get; set; }
        public int FeeStructureId { get; set; }
        public string? DueStatus { get; set; }
        public bool? OverDue { get; set; }
        public Guid? AccountId { get; set; }
        public DateOnly DueDate { get; set; }
        public ChallanBreakupSummary? Summary { get; set; }
    }
}

namespace IMS.Services
{
    /// <summary>Legacy BAS concession calculation (fixed amount split across frequencies, or percentage of net fee).</summary>
    public static class TaxCalculationExtension
    {
        public static decimal ApplyConcessionOnAmount(
            decimal netFeeAmount, int totalFrequencyCount, IMS.Enums.CalculationTypeEnum? calculationType, double calculationValue)
        {
            if (calculationType is null) return 0m;
            var divisor = Math.Max(1, totalFrequencyCount);
            return calculationType.Value switch
            {
                IMS.Enums.CalculationTypeEnum.Fixed => (decimal)Math.Abs(calculationValue / divisor),
                IMS.Enums.CalculationTypeEnum.Percentage => Math.Abs(netFeeAmount * (decimal)calculationValue / 100m),
                _ => 0m,
            };
        }
    }
}

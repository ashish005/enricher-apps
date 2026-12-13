using System;
using System.ComponentModel.DataAnnotations;
using IMS.Enums;
using Shared.Core.Domains;

namespace IMS.CoreEntities
{
    // ---- Legacy BAS master/identity types referenced by edu domain navigations ----
    // Accounting/finance entities (Account, AccountTransaction, Receipt, Sale,
    // TaxMapper, VoucherType, VoucherConfig) are managed by enricher-ai-extension.
    // edu keeps only operational records plus external references to ai-extension.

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

    public class OrgTask : OrgEntityAudit
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    // User management (accounts, identity, auth) also lives in enricher-ai-extension;
    // edu profiles link via ExternalSubject / ExternalAccountRef only.

    public class Employee : OrgEntityAudit
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }

        [StringLength(200)]
        public string? EmailId { get; set; }

        [StringLength(30)]
        public string? MobileNo { get; set; }

        [StringLength(200)]
        public string? ExternalSubject { get; set; }

        [StringLength(200)]
        public string? ExternalAccountRef { get; set; }
    }

    public class ProfileDocument : OrgEntityAudit
    {
        public Guid Id { get; set; }
        public string? FileUrl { get; set; }
        public string? FileName { get; set; }
    }

    // ---- Operational fee aggregation DTOs (not accounting records) ----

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

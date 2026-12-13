using System;
using System.Linq;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using System.Globalization;

using Shared.Core.Domains;
using IMS.CoreEntities;
using IMS.Enums;
using Status = IMS.Enums.OrgStatusEnum;
namespace IMS.Services
{
    public class FeeTypeViewSummary
    {
        public int FeeTypeId { get; set; }
        public string FeeTypeName { get; set; }
        public int Count { get; set; }
        public decimal Amount { get; set; }
        public decimal TaxAmount { get; set; }
        public int? SortOrder { get; set; }
    }
    public static class FeeStructureExtension
    {
        public static IQueryable<dynamic> GetYearMonthWiseSummaryBreakup(this IQueryable<FeeStructureSchedule> FeeSchedules) => FeeSchedules?
            .Where(r => r.IsDeleted != true && r.Status == Status.Active)
            .GroupBy(x => new { Year = x.SchDate.Year, Month = x.SchDate.Month })
            .Select(g => new
            {
                Year = g.Key.Year,
                Month = g.Key.Month,

                Name = new DateTime(g.Key.Year, g.Key.Month, 01).ToString("MMM yyyy"),

                TotalFee = g.Sum(r => r.Amount + r.TaxAmount),
                TotalAmount = g.Sum(r => r.Amount),
                TotalTax = g.Sum(r => r.TaxAmount),
                FeeTypes = g.Select(r => new
                {
                    FeeTypeName = r.FeeStructure.FeeType.Name,
                    Amount = r.Amount,
                    TaxAmount = r.TaxAmount,
                    //SortOrder = r.SortOrder
                })
            }).OrderBy(x => x.Year).ThenBy(m => m.Month)
            .AsQueryable();

        public static IQueryable<FeeTypeViewSummary> GetFeeTypeWiseSummaryBreakup(this IQueryable<FeeStructureSchedule> FeeSchedules) => FeeSchedules?
            .Where(r => r.IsDeleted != true && r.Status == Status.Active)
            .GroupBy(x => new { FeeTypeId = x.FeeStructure.FeeTypeId, FeeTypeName = x.FeeStructure.FeeType.Name })
            .Select(g => new FeeTypeViewSummary
            {
                FeeTypeId = g.Key.FeeTypeId,
                FeeTypeName = g.Key.FeeTypeName,

                Count = g.Count(),
                Amount = g.Sum(r => r.Amount),
                TaxAmount = g.Sum(r => r.TaxAmount),
                //FineAmountPerDay = g.Sum(r=> r.FineAmountPerDay),
                SortOrder = g.FirstOrDefault().FeeStructure.FeeType.SortOrder ?? 0
            }).AsQueryable();

        public static FeeSummaryInfo GetSummary(this IQueryable<FeeStructureSchedule> FeeSchedules) => FeeSchedules?
            .Where(r => r.IsDeleted != true && r.Status == Status.Active)
            .Aggregate(new FeeSummaryInfo(), (FeeSummaryInfo acc, FeeStructureSchedule x) => new FeeSummaryInfo
            {
                TotalAmount = acc.TotalAmount + x.Amount,
                TotalTaxAmount = acc.TotalTaxAmount + x.TaxAmount,

                NetPayAmount = acc.NetPayAmount + x.Amount + x.TaxAmount
            });

        public static IQueryable<dynamic> GetFeePlanStructure(this IQueryable<FeeStructureSchedule> FeeSchedules, FeeConcessionType? FeeConcessionType) => FeeSchedules?
            .Where(r => r.IsDeleted != true && r.Status == Status.Active)
            .GroupBy(r => new { FeePlanId = r.FeeStructure.FeePlanId, Year = r.SchDate.Year, Month = r.SchDate.Month })
            .OrderBy(x => x.Key.Year).ThenBy(m => m.Key.Month)
            .Select(g => new
            {
                DueDate = new DateTime(g.Key.Year, g.Key.Month, DateTime.DaysInMonth(g.Key.Year, g.Key.Month)),
                Details = g.Select(p => new
                {
                    FeeStructureId = p.FeeStructureId,
                    Amount = p.Amount,
                    TaxAmount = p.TaxAmount,
                    Concession = TaxCalculationExtension.ApplyConcessionOnAmount(p.Amount, 1, (null == FeeConcessionType) ? null : FeeConcessionType.CalculationType, (null == FeeConcessionType) ? 0 : FeeConcessionType.CalculationValue),
                    SchDate = p.SchDate,
                }).ToList()
            }).AsQueryable();

        public static decimal? GetFeePlanScheduleTotal(this IQueryable<FeeStructureSchedule> FeeSchedules, FeeConcessionType? FeeConcessionType) => FeeSchedules?
            .Where(r => r.IsDeleted != true && r.Status == Status.Active)
            .AsQueryable()
            .Aggregate(0m, (decimal acc, FeeStructureSchedule x) => acc + x.Amount + x.TaxAmount - TaxCalculationExtension.ApplyConcessionOnAmount(x.Amount, 1, (null == FeeConcessionType) ? null : FeeConcessionType.CalculationType, (null == FeeConcessionType) ? 0 : FeeConcessionType.CalculationValue));
    }
}

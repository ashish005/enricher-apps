using System;
using Shared.Core;
using IMS.Enums;

namespace Edu.CoreEntities
{
    public class FeeConcessionType : OrgEntityAudit
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Code { get; set; }
        public CalculationTypeEnum? CalculationType { get; set; }
        public Double CalculationValue { get; set; }
        public string? Remark { get; set; }
        public int ReservationCategoryId { get; set; }
        public virtual UserReservationCategoryType ReservationCategory { get; set; } = null!;

        // public bool IsFixedType { get { return CalculationTypeEnum.Fixed.Equals(CalculationType); } }
        // public bool IsPercentageType { get { return CalculationTypeEnum.Percentage.Equals(CalculationType); } }

        // public decimal CalculateConcessionAmount(decimal NetFeeAmount, int totalFrequencyCount)
        // {
        //     if (IsFixedType) { return (decimal)Math.Abs(CalculationValue/ totalFrequencyCount); }
        //     else if (IsPercentageType) { return (decimal)Math.Abs(NetFeeAmount * (decimal)CalculationValue / 100); }
        //     return 0;
        // }

        // public decimal ApplyConcessionOnAmount(decimal NetFeeAmount, int totalFrequencyCount) => NetFeeAmount - CalculateConcessionAmount(NetFeeAmount, totalFrequencyCount);
    }
}

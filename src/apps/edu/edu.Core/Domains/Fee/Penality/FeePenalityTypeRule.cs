using System;
using Shared.Core.Domains;
using IMS.Enums;
namespace IMS.CoreEntities
{
    public class FeePenalityTypeRule : OrgEntityAudit
    {
        public int Id { get; set; }
        public int PenalityTypeId { get; set; }
        // Full Due/ Balance Due
        //public bool IsBalanceDue {get; set; }

        //public int UserTypeId {get; set; }
        public int FromDay { get; set; }
        public int ToDay { get; set; }
        public float Value { get; set; }
        public PenaltyFrequencyEnum PenaltyFrequency { get; set; }
        public CalculationTypeEnum? CalculationType { get; set; }
        public virtual FeePenalityType PenalityType { get; set; } = null!;
        //public virtual UserType UserType {get; set; }
        public bool IsDayRangePenalty { get { return PenaltyFrequencyEnum.DayRange.Equals(PenaltyFrequency); } }
        public bool IsDailyPenalty { get { return PenaltyFrequencyEnum.Daily.Equals(PenaltyFrequency); } }

        public bool IsFixedType { get { return CalculationTypeEnum.Fixed.Equals(CalculationType); } }
        public bool IsPercentageType { get { return CalculationTypeEnum.Percentage.Equals(CalculationType); } }

        public decimal CalculateAmount(decimal NetFeeAmount, DateOnly dueDate)
        {
            return (IsFixedType) ? (decimal)Math.Abs(Value) : (decimal)Math.Abs(NetFeeAmount * (decimal)Value / 100);
        }
    }
}

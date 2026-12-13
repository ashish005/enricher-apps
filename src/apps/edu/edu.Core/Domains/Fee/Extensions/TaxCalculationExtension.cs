using System;
using System.ComponentModel.DataAnnotations;
using IMS.Enums;
using Shared.Core.Domains;

namespace IMS.CoreEntities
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

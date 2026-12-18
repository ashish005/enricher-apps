using Shared.Core;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record PayoutHeadCatalogItem(
    string Name,
    PayoutBasisEnum Basis,
    PayoutFrequencyEnum Frequency
);

internal static class PayoutCatalog
{
    internal static readonly PayoutHeadCatalogItem[] DriverPayoutHeads =
    [
        new("Fixed Salary", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Per Km Incentive", PayoutBasisEnum.PerKm, PayoutFrequencyEnum.Monthly),
        new("Booking Incentive", PayoutBasisEnum.PerBooking, PayoutFrequencyEnum.Monthly),
        new("Attendance Bonus", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Night Shift Allowance", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Fuel Allowance", PayoutBasisEnum.PerKm, PayoutFrequencyEnum.Monthly),
        new("Maintenance Allowance", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Referral Bonus", PayoutBasisEnum.PerBooking, PayoutFrequencyEnum.Monthly),
        new("Performance Bonus", PayoutBasisEnum.RevenueShare, PayoutFrequencyEnum.Monthly),
        new("Deduction - Damage", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Deduction - Traffic Violation", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Deduction - Late Arrival", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
    ];

    internal static readonly PayoutHeadCatalogItem[] VehiclePayoutHeads =
    [
        new("Lease Share", PayoutBasisEnum.LeaseShare, PayoutFrequencyEnum.Monthly),
        new("Revenue Share", PayoutBasisEnum.RevenueShare, PayoutFrequencyEnum.Monthly),
        new("Fixed Lease Rent", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Per Km Revenue", PayoutBasisEnum.PerKm, PayoutFrequencyEnum.Monthly),
        new("Maintenance Recovery", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Insurance Recovery", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Damage Recovery", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Late Fee Recovery", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Early Termination Fee", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Excess Mileage Charge", PayoutBasisEnum.PerKm, PayoutFrequencyEnum.Monthly),
    ];
}
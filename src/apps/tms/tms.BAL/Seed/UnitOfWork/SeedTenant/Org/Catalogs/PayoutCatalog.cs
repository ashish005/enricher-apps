using Shared.Core;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record PayoutHeadCatalogItem(
    string Name,
    string Code,
    PayoutBasisEnum Basis,
    PayoutFrequencyEnum Frequency
);

internal static class PayoutCatalog
{
    internal static readonly PayoutHeadCatalogItem[] DriverPayoutHeads =
    [
        new("Fixed Salary", "FIXED_SALARY", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Per Km Incentive", "PER_KM_INCENTIVE", PayoutBasisEnum.PerKm, PayoutFrequencyEnum.Monthly),
        new("Booking Incentive", "BOOKING_INCENTIVE", PayoutBasisEnum.PerBooking, PayoutFrequencyEnum.Monthly),
        new("Attendance Bonus", "ATTENDANCE_BONUS", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Night Shift Allowance", "NIGHT_SHIFT_ALLOWANCE", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Fuel Allowance", "FUEL_ALLOWANCE", PayoutBasisEnum.PerKm, PayoutFrequencyEnum.Monthly),
        new("Maintenance Allowance", "MAINTENANCE_ALLOWANCE", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Referral Bonus", "REFERRAL_BONUS", PayoutBasisEnum.PerBooking, PayoutFrequencyEnum.Monthly),
        new("Performance Bonus", "PERFORMANCE_BONUS", PayoutBasisEnum.RevenueShare, PayoutFrequencyEnum.Monthly),
        new("Deduction - Damage", "DED_DAMAGE", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Deduction - Traffic Violation", "DED_TRAFFIC_VIOLATION", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Deduction - Late Arrival", "DED_LATE_ARRIVAL", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
    ];

    internal static readonly PayoutHeadCatalogItem[] VehiclePayoutHeads =
    [
        new("Lease Share", "LEASE_SHARE", PayoutBasisEnum.LeaseShare, PayoutFrequencyEnum.Monthly),
        new("Revenue Share", "REVENUE_SHARE", PayoutBasisEnum.RevenueShare, PayoutFrequencyEnum.Monthly),
        new("Fixed Lease Rent", "FIXED_LEASE_RENT", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Per Km Revenue", "PER_KM_REVENUE", PayoutBasisEnum.PerKm, PayoutFrequencyEnum.Monthly),
        new("Maintenance Recovery", "MAINTENANCE_RECOVERY", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Insurance Recovery", "INSURANCE_RECOVERY", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Damage Recovery", "DAMAGE_RECOVERY", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Late Fee Recovery", "LATE_FEE_RECOVERY", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Early Termination Fee", "EARLY_TERMINATION_FEE", PayoutBasisEnum.Fixed, PayoutFrequencyEnum.Monthly),
        new("Excess Mileage Charge", "EXCESS_MILEAGE_CHARGE", PayoutBasisEnum.PerKm, PayoutFrequencyEnum.Monthly),
    ];
}
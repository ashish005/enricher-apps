using Shared.Core;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record InspectionHeadCatalogItem(
    string Name,
    string Code,
    bool CertificateRequired,
    int? RecurringMonths,
    string? CertificateTypeName
);

internal static class InspectionCatalog
{
    internal static readonly InspectionHeadCatalogItem[] Heads =
    [
        new("Battery State of Health", "BATTERY_SOH", false, 6, null),
        new("Charging Port & Cable", "CHARGING_PORT", false, 6, null),
        new("Tyres & Brakes", "TYRES_BRAKES", false, 6, null),
        new("Lights & Indicators", "LIGHTS_INDICATORS", false, 6, null),
        new("Body & Glass", "BODY_GLASS", false, 12, null),
        new("Suspension & Steering", "SUSPENSION_STEERING", false, 12, null),
        new("Coolant Level & Hoses", "COOLANT_LEVEL", false, 6, null),
        new("Brake Fluid Level", "BRAKE_FLUID", false, 6, null),
        new("Drive Belt Condition", "DRIVE_BELT", false, 12, null),
        new("Air Filter Condition", "AIR_FILTER", false, 12, null),
        new("Cabin Filter", "CABIN_FILTER", false, 12, null),
        new("Wheel Alignment", "WHEEL_ALIGNMENT", false, 12, null),
        new("Battery Terminals", "BATTERY_TERMINALS", false, 6, null),
        new("High Voltage Cables", "HV_CABLES", false, 12, null),
        new("Regenerative Braking", "REGEN_BRAKING", false, 12, null),
    ];
}
using Shared.Core;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record InspectionHeadCatalogItem(
    string Name,
    bool CertificateRequired,
    int? RecurringMonths,
    string? CertificateTypeName
);

internal static class InspectionCatalog
{
    internal static readonly InspectionHeadCatalogItem[] Heads =
    [
        new("Battery State of Health", false, 6, null),
        new("Charging Port & Cable", false, 6, null),
        new("Tyres & Brakes", false, 6, null),
        new("Lights & Indicators", false, 6, null),
        new("Body & Glass", false, 12, null),
        new("Suspension & Steering", false, 12, null),
        new("Coolant Level & Hoses", false, 6, null),
        new("Brake Fluid Level", false, 6, null),
        new("Drive Belt Condition", false, 12, null),
        new("Air Filter Condition", false, 12, null),
        new("Cabin Filter", false, 12, null),
        new("Wheel Alignment", false, 12, null),
        new("Battery Terminals", false, 6, null),
        new("High Voltage Cables", false, 12, null),
        new("Regenerative Braking", false, 12, null),
    ];
}
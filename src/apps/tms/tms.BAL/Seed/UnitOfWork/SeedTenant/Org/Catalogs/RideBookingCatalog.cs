using Shared.Core;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record RideBookingTypeCatalogItem(
    string Name,
    string Code
);

internal static class RideBookingCatalog
{
    internal static readonly RideBookingTypeCatalogItem[] Types =
    [
        new("Scheduled Ride", "SCHEDULED_RIDE"),
        new("Airport Transfer", "AIRPORT_TRANSFER"),
        new("Point to Point", "POINT_TO_POINT"),
        new("Hourly Rental", "HOURLY_RENTAL"),
        new("Outstation", "OUTSTATION"),
        new("Package Tour", "PACKAGE_TOUR"),
    ];
}
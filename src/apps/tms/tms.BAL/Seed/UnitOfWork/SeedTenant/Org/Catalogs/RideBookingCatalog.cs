using Shared.Core;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record RideBookingTypeCatalogItem(
    string Name
);

internal static class RideBookingCatalog
{
    internal static readonly RideBookingTypeCatalogItem[] Types =
    [
        new("Scheduled Ride"),
        new("Airport Transfer"),
        new("Point to Point"),
        new("Hourly Rental"),
        new("Outstation"),
        new("Package Tour"),
    ];
}
using System;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record TransportShiftCatalogItem(
    string Name,
    TimeSpan StartFrom,
    TimeSpan EndTime
);

internal static class TransportShiftCatalog
{
    internal static readonly TransportShiftCatalogItem[] Shifts =
    [
        new("Day Shift", new TimeSpan(6, 0, 0), new TimeSpan(14, 0, 0)),
        new("Night Shift", new TimeSpan(22, 0, 0), new TimeSpan(6, 0, 0)),
        new("Morning Shift", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0)),
        new("Evening Shift", new TimeSpan(14, 0, 0), new TimeSpan(22, 0, 0)),
        new("Split Shift", new TimeSpan(7, 0, 0), new TimeSpan(15, 0, 0)),
        new("24 Hour Shift", new TimeSpan(0, 0, 0), new TimeSpan(23, 59, 0)),
    ];
}
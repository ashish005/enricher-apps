using System;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record TransportShiftCatalogItem(
    string Name,
    TimeSpan StartFrom,
    TimeSpan EndTime,
    string Code
);

internal static class TransportShiftCatalog
{
    internal static readonly TransportShiftCatalogItem[] Shifts =
    [
        new("Day Shift", new TimeSpan(6, 0, 0), new TimeSpan(14, 0, 0), "DAY_SHIFT"),
        new("Night Shift", new TimeSpan(22, 0, 0), new TimeSpan(6, 0, 0), "NIGHT_SHIFT"),
        new("Morning Shift", new TimeSpan(8, 0, 0), new TimeSpan(16, 0, 0), "MORNING_SHIFT"),
        new("Evening Shift", new TimeSpan(14, 0, 0), new TimeSpan(22, 0, 0), "EVENING_SHIFT"),
        new("Split Shift", new TimeSpan(7, 0, 0), new TimeSpan(15, 0, 0), "SPLIT_SHIFT"),
        new("24 Hour Shift", new TimeSpan(0, 0, 0), new TimeSpan(23, 59, 0), "SHIFT_24H"),
    ];
}
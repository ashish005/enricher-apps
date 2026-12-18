using Shared.Core;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record MetricUnitCatalogItem(
    string Name,
    string SortName,
    string Code
);

internal static class MetricUnitCatalog
{
    internal static readonly MetricUnitCatalogItem[] Units =
    [
        new("km", "km", "KM"),
        new("mi", "mi", "MI"),
        new("hr", "hr", "HR"),
        new("pc", "pc", "PC"),
        new("kg", "kg", "KG"),
        new("L", "L", "LITRE"),
        new("kWh", "kWh", "KWH"),
    ];
}
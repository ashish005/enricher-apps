using Shared.Core;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record MetricUnitCatalogItem(
    string Name,
    string SortName
);

internal static class MetricUnitCatalog
{
    internal static readonly MetricUnitCatalogItem[] Units =
    [
        new("km", "km"),
        new("mi", "mi"),
        new("hr", "hr"),
        new("pc", "pc"),
        new("kg", "kg"),
        new("L", "L"),
        new("kWh", "kWh"),
    ];
}
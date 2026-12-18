using Shared.Core;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record FuelCatalogItem(
    string Name
);

internal static class FuelCatalog
{
    internal static readonly FuelCatalogItem[] Fuels =
    [
        new("Electricity"),
        new("Petrol"),
        new("Diesel"),
        new("CNG"),
        new("LPG"),
        new("Hybrid"),
        new("Hydrogen"),
    ];
}
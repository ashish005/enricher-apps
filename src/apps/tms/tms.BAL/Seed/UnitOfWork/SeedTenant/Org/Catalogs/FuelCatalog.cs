using Shared.Core;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record FuelCatalogItem(
    string Name,
    string Code
);

internal static class FuelCatalog
{
    internal static readonly FuelCatalogItem[] Fuels =
    [
        new("Electricity", "ELECTRICITY"),
        new("Petrol", "PETROL"),
        new("Diesel", "DIESEL"),
        new("CNG", "CNG"),
        new("LPG", "LPG"),
        new("Hybrid", "HYBRID"),
        new("Hydrogen", "HYDROGEN"),
    ];
}
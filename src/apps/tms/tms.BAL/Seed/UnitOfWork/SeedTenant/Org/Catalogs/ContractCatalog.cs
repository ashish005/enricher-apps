using Shared.Core;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record ContractCatalogItem(
    string Name
);

internal static class ContractCatalog
{
    internal static readonly ContractCatalogItem[] Types =
    [
        new("Owned"),
        new("Leased"),
        new("Rented"),
        new("Contractor Owned"),
        new("Financed"),
    ];
}
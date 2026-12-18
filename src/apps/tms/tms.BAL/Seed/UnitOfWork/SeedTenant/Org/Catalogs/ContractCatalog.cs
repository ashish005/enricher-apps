using Shared.Core;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record ContractCatalogItem(
    string Name,
    string Code
);

internal static class ContractCatalog
{
    internal static readonly ContractCatalogItem[] Types =
    [
        new("Owned", "OWNED"),
        new("Leased", "LEASED"),
        new("Rented", "RENTED"),
        new("Contractor Owned", "CONTRACTOR_OWNED"),
        new("Financed", "FINANCED"),
    ];
}
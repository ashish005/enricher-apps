using Shared.Core;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record InsuranceTypeCatalogItem(
    string Name
);

internal static class InsuranceCatalog
{
    internal static readonly InsuranceTypeCatalogItem[] Types =
    [
        new("Comprehensive"),
        new("Third Party"),
        new("Zero Depreciation"),
        new("Own Damage"),
    ];
}
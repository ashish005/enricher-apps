using Shared.Core;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record InsuranceTypeCatalogItem(
    string Name,
    string Code
);

internal static class InsuranceCatalog
{
    internal static readonly InsuranceTypeCatalogItem[] Types =
    [
        new("Comprehensive", "COMPREHENSIVE"),
        new("Third Party", "THIRD_PARTY"),
        new("Zero Depreciation", "ZERO_DEPRECIATION"),
        new("Own Damage", "OWN_DAMAGE"),
    ];
}
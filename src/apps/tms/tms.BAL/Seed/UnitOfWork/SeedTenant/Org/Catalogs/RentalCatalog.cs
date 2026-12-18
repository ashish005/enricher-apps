using Shared.Core;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record RentalPlanCatalogItem(
    string Name,
    string VehicleModelName,
    RentalPlanType PlanType,
    int Duration,
    decimal RateMultiplier,
    decimal BaseRate,
    decimal SecurityDeposit,
    bool EnergyIncluded,
    bool IncludesMaintenance,
    bool IncludesInsurance,
    string CurrencyCode
);

internal static class RentalCatalog
{
    internal static readonly RentalPlanCatalogItem[] Plans =
    [
        // Electric Bike
        new("Electric Bike - Daily", "Electric Bike", RentalPlanType.Daily, 1, 1.0m, 499, 499, true, true, true, "INR"),
        new("Electric Bike - Weekly", "Electric Bike", RentalPlanType.Weekly, 7, 6.0m, 2994, 2994, true, true, true, "INR"),
        new("Electric Bike - Monthly", "Electric Bike", RentalPlanType.Monthly, 30, 20.0m, 9980, 9980, true, true, true, "INR"),
        new("Electric Bike - Lease", "Electric Bike", RentalPlanType.Lease, 12, 20.0m, 9980, 49900, true, true, true, "INR"),
        // Electric Scooter
        new("Electric Scooter - Daily", "Electric Scooter", RentalPlanType.Daily, 1, 1.0m, 399, 399, true, true, true, "INR"),
        new("Electric Scooter - Weekly", "Electric Scooter", RentalPlanType.Weekly, 7, 6.0m, 2394, 2394, true, true, true, "INR"),
        new("Electric Scooter - Monthly", "Electric Scooter", RentalPlanType.Monthly, 30, 20.0m, 7980, 7980, true, true, true, "INR"),
        new("Electric Scooter - Lease", "Electric Scooter", RentalPlanType.Lease, 12, 20.0m, 7980, 39900, true, true, true, "INR"),
        // Electric Car
        new("Electric Car - Daily", "Electric Car", RentalPlanType.Daily, 1, 1.0m, 2499, 2499, true, true, true, "INR"),
        new("Electric Car - Weekly", "Electric Car", RentalPlanType.Weekly, 7, 6.0m, 14994, 14994, true, true, true, "INR"),
        new("Electric Car - Monthly", "Electric Car", RentalPlanType.Monthly, 30, 20.0m, 49980, 49980, true, true, true, "INR"),
        new("Electric Car - Lease", "Electric Car", RentalPlanType.Lease, 12, 20.0m, 49980, 249900, true, true, true, "INR"),
        // Petrol Bike
        new("Petrol Bike - Daily", "Petrol Bike", RentalPlanType.Daily, 1, 1.0m, 299, 299, false, true, true, "INR"),
        new("Petrol Bike - Weekly", "Petrol Bike", RentalPlanType.Weekly, 7, 6.0m, 1794, 1794, false, true, true, "INR"),
        new("Petrol Bike - Monthly", "Petrol Bike", RentalPlanType.Monthly, 30, 20.0m, 5980, 5980, false, true, true, "INR"),
        new("Petrol Bike - Lease", "Petrol Bike", RentalPlanType.Lease, 12, 20.0m, 5980, 29900, false, true, true, "INR"),
        // Petrol Car
        new("Petrol Car - Daily", "Petrol Car", RentalPlanType.Daily, 1, 1.0m, 1499, 1499, false, true, true, "INR"),
        new("Petrol Car - Weekly", "Petrol Car", RentalPlanType.Weekly, 7, 6.0m, 8994, 8994, false, true, true, "INR"),
        new("Petrol Car - Monthly", "Petrol Car", RentalPlanType.Monthly, 30, 20.0m, 29980, 29980, false, true, true, "INR"),
        new("Petrol Car - Lease", "Petrol Car", RentalPlanType.Lease, 12, 20.0m, 29980, 149900, false, true, true, "INR"),
    ];
}
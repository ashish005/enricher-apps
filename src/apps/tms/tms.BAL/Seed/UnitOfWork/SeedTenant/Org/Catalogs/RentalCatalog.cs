using Shared.Core;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record RentalPlanCatalogItem(
    string Name,
    string VehicleModelName,
    string VehicleModelCode,
    RentalPlanType PlanType,
    int Duration,
    decimal RateMultiplier,
    decimal BaseRate,
    decimal SecurityDeposit,
    bool EnergyIncluded,
    bool IncludesMaintenance,
    bool IncludesInsurance,
    string CurrencyCode,
    string Code
);

internal static class RentalCatalog
{
    internal static readonly RentalPlanCatalogItem[] Plans =
    [
        // Electric Bike
        new("Electric Bike - Daily", "Electric Bike", "FORTUNER", RentalPlanType.Daily, 1, 1.0m, 499, 499, true, true, true, "INR", "BIKE_ELECTRIC_DAILY"),
        new("Electric Bike - Weekly", "Electric Bike", "FORTUNER", RentalPlanType.Weekly, 7, 6.0m, 2994, 2994, true, true, true, "INR", "BIKE_ELECTRIC_WEEKLY"),
        new("Electric Bike - Monthly", "Electric Bike", "FORTUNER", RentalPlanType.Monthly, 30, 20.0m, 9980, 9980, true, true, true, "INR", "BIKE_ELECTRIC_MONTHLY"),
        new("Electric Bike - Lease", "Electric Bike", "FORTUNER", RentalPlanType.Lease, 12, 20.0m, 9980, 49900, true, true, true, "INR", "BIKE_ELECTRIC_LEASE"),
        // Electric Scooter
        new("Electric Scooter - Daily", "Electric Scooter", "COROLLA_CROSS", RentalPlanType.Daily, 1, 1.0m, 399, 399, true, true, true, "INR", "SCOOTER_ELECTRIC_DAILY"),
        new("Electric Scooter - Weekly", "Electric Scooter", "COROLLA_CROSS", RentalPlanType.Weekly, 7, 6.0m, 2394, 2394, true, true, true, "INR", "SCOOTER_ELECTRIC_WEEKLY"),
        new("Electric Scooter - Monthly", "Electric Scooter", "COROLLA_CROSS", RentalPlanType.Monthly, 30, 20.0m, 7980, 7980, true, true, true, "INR", "SCOOTER_ELECTRIC_MONTHLY"),
        new("Electric Scooter - Lease", "Electric Scooter", "COROLLA_CROSS", RentalPlanType.Lease, 12, 20.0m, 7980, 39900, true, true, true, "INR", "SCOOTER_ELECTRIC_LEASE"),
        // Electric Car
        new("Electric Car - Daily", "Electric Car", "XUV300", RentalPlanType.Daily, 1, 1.0m, 2499, 2499, true, true, true, "INR", "CAR_ELECTRIC_DAILY"),
        new("Electric Car - Weekly", "Electric Car", "XUV300", RentalPlanType.Weekly, 7, 6.0m, 14994, 14994, true, true, true, "INR", "CAR_ELECTRIC_WEEKLY"),
        new("Electric Car - Monthly", "Electric Car", "XUV300", RentalPlanType.Monthly, 30, 20.0m, 49980, 49980, true, true, true, "INR", "CAR_ELECTRIC_MONTHLY"),
        new("Electric Car - Lease", "Electric Car", "XUV300", RentalPlanType.Lease, 12, 20.0m, 49980, 249900, true, true, true, "INR", "CAR_ELECTRIC_LEASE"),
        // Petrol Bike
        new("Petrol Bike - Daily", "Petrol Bike", "ALTURAS_G4", RentalPlanType.Daily, 1, 1.0m, 299, 299, false, true, true, "INR", "BIKE_PETROL_DAILY"),
        new("Petrol Bike - Weekly", "Petrol Bike", "ALTURAS_G4", RentalPlanType.Weekly, 7, 6.0m, 1794, 1794, false, true, true, "INR", "BIKE_PETROL_WEEKLY"),
        new("Petrol Bike - Monthly", "Petrol Bike", "ALTURAS_G4", RentalPlanType.Monthly, 30, 20.0m, 5980, 5980, false, true, true, "INR", "BIKE_PETROL_MONTHLY"),
        new("Petrol Bike - Lease", "Petrol Bike", "ALTURAS_G4", RentalPlanType.Lease, 12, 20.0m, 5980, 29900, false, true, true, "INR", "BIKE_PETROL_LEASE"),
        // Petrol Car
        new("Petrol Car - Daily", "Petrol Car", "TUCSON", RentalPlanType.Daily, 1, 1.0m, 1499, 1499, false, true, true, "INR", "CAR_PETROL_DAILY"),
        new("Petrol Car - Weekly", "Petrol Car", "TUCSON", RentalPlanType.Weekly, 7, 6.0m, 8994, 8994, false, true, true, "INR", "CAR_PETROL_WEEKLY"),
        new("Petrol Car - Monthly", "Petrol Car", "TUCSON", RentalPlanType.Monthly, 30, 20.0m, 29980, 29980, false, true, true, "INR", "CAR_PETROL_MONTHLY"),
        new("Petrol Car - Lease", "Petrol Car", "TUCSON", RentalPlanType.Lease, 12, 20.0m, 29980, 149900, false, true, true, "INR", "CAR_PETROL_LEASE"),
    ];
}
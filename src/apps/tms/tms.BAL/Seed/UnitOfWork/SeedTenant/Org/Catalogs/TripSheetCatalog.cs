using Shared.Core;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record TripSheetLineTypeCatalogItem(
    string Name,
    string Code
);

internal sealed record TripSheetLineHeadCatalogItem(
    string Name,
    string LineType,
    bool IsBookingReceipt,
    bool NeedApproval,
    bool NeedBill,
    bool IsExpenseHead,
    bool IsIncomeHead,
    bool IsLedgerRequired,
    PaymentMethod? DefaultPaymentMethod,
    string MetricUnit,
    string Code
);

internal static class TripSheetCatalog
{
    internal static readonly TripSheetLineTypeCatalogItem[] LineTypes =
    [
        new("Receipt", "RECEIPT"),
        new("Expense", "EXPENSE"),
        new("Income", "INCOME"),
        new("Adjustment", "ADJUSTMENT"),
    ];

    internal static readonly TripSheetLineHeadCatalogItem[] LineHeads =
    [
        new("Trip Receipt", "RECEIPT", true, true, true, false, false, true, PaymentMethod.Cash, "km", "HEAD_TRIP_RECEIPT"),
        new("Charging Cost", "EXPENSE", false, true, true, true, true, false, PaymentMethod.EnricherAiPay, "kWh", "HEAD_CHARGING_COST"),
        new("Maintenance", "EXPENSE", false, true, false, true, false, false, PaymentMethod.EnricherAiPay, "pc", "HEAD_MAINTENANCE"),
        new("Fuel Cost", "EXPENSE", false, true, true, true, false, false, PaymentMethod.EnricherAiPay, "L", "HEAD_FUEL_COST"),
        new("Toll Charges", "EXPENSE", false, true, false, false, false, false, PaymentMethod.Cash, "pc", "HEAD_TOLL"),
        new("Parking Charges", "EXPENSE", false, true, false, false, false, false, PaymentMethod.Cash, "pc", "HEAD_PARKING"),
        new("Driver Allowance", "EXPENSE", false, true, true, false, false, false, PaymentMethod.Cash, "pc", "HEAD_DRIVER_ALLOWANCE"),
        new("Other Expense", "EXPENSE", false, true, false, false, false, false, PaymentMethod.Cash, "pc", "HEAD_OTHER_EXPENSE"),
        new("Incentive Income", "INCOME", false, false, false, false, true, false, PaymentMethod.EnricherAiPay, "pc", "HEAD_INCENTIVE_INCOME"),
        new("Adjustment", "ADJUSTMENT", false, false, false, false, false, false, PaymentMethod.Cash, "pc", "HEAD_ADJUSTMENT"),
    ];
}
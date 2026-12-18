using Shared.Core;
using TMS.Enums;

namespace TMS.BAL.Seed.UnitOfWork.SeedTenant.Org.Catalogs;

internal sealed record TripSheetLineTypeCatalogItem(
    string Name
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
    string MetricUnit
);

internal static class TripSheetCatalog
{
    internal static readonly TripSheetLineTypeCatalogItem[] LineTypes =
    [
        new("Receipt"),
        new("Expense"),
        new("Income"),
        new("Adjustment"),
    ];

    internal static readonly TripSheetLineHeadCatalogItem[] LineHeads =
    [
        new("Trip Receipt", "Receipt", true, true, true, false, false, true, PaymentMethod.Cash, "km"),
        new("Charging Cost", "Expense", false, true, true, true, true, false, PaymentMethod.EnricherAiPay, "kWh"),
        new("Maintenance", "Expense", false, true, false, true, false, false, PaymentMethod.EnricherAiPay, "pc"),
        new("Fuel Cost", "Expense", false, true, true, true, false, false, PaymentMethod.EnricherAiPay, "L"),
        new("Toll Charges", "Expense", false, true, true, false, false, false, PaymentMethod.Cash, "pc"),
        new("Parking Charges", "Expense", false, true, false, false, false, false, PaymentMethod.Cash, "pc"),
        new("Driver Allowance", "Expense", false, true, true, false, false, false, PaymentMethod.Cash, "pc"),
        new("Other Expense", "Expense", false, true, false, false, false, false, PaymentMethod.Cash, "pc"),
        new("Incentive Income", "Income", false, false, false, false, true, false, PaymentMethod.EnricherAiPay, "pc"),
        new("Adjustment", "Adjustment", false, false, false, false, false, false, PaymentMethod.Cash, "pc"),
    ];
}
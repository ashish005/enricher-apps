using System.ComponentModel.DataAnnotations;
using Shared.Core;
using TMS.Enums;

namespace TMS.DomainEntities;

/// <summary>
/// Trip-sheet line head (receipt/expense classification). Account mapping and payment
/// prefill reference enricher-ai-extension/shared vocabularies — no local finance rows.
/// </summary>
public class TripSheetLineHead : OrgEntityAudit
{
    public int Id { get; set; }
    public int TripSheetLineTypeId { get; set; }
    public int? MetricUnitTypeId { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [StringLength(50)]
    public string Code { get; set; } = null!;

    /// <summary>Enricher-ai-extension chart-of-accounts id for ledger posting.</summary>
    [StringLength(100)]
    public string? ExternalAccountRef { get; set; }

    public bool HasMeasurement { get; set; }
    public bool NeedApproval { get; set; }
    public bool NeedBill { get; set; }
    public bool IsBookingReceipt { get; set; }
    public bool IsExpenseHead { get; set; }
    public bool IsIncomeHead { get; set; }
    public bool IsLedgerRequired { get; set; }

    /// <summary>Prefilled shared payment method for lines of this head.</summary>
    public PaymentMethod? DefaultPaymentMethod { get; set; }

    public virtual MetricUnitType? MetricUnitType { get; set; }
    public virtual TripSheetLineType TripSheetLineType { get; set; } = null!;
}

using Shared.Core.Domains;

namespace TMS.DomainEntities;

/// <summary>One receipt/expense line on a trip sheet. BillDocId is an enricher-ai-extension finance-document ref.</summary>
public class TripSheetLine : OrgEntityAudit
{
    public int Id { get; set; }
    public int TripSheetId { get; set; }
    public int TripSheetLineHeadId { get; set; }

    /// <summary>Display-only measurement (qty etc.). No calculation uses it.</summary>
    public double MeasurementValue { get; set; }

    public decimal Amount { get; set; }
    public int? BillDocId { get; set; }
    public string? ApprovalStatus { get; set; }
    public DateOnly ApprovalDate { get; set; }

    public virtual TripSheet TripSheet { get; set; } = null!;
    public virtual TripSheetLineHead TripSheetLineHead { get; set; } = null!;
}

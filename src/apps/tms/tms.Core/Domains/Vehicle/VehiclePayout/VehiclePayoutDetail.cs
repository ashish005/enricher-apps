using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace TMS.DomainEntities;

/// <summary>Calculated vehicle payout line. BasisValue/BasisUnit snapshot the calc inputs.</summary>
public class VehiclePayoutDetail : OrgEntityAudit
{
    public int Id { get; set; }
    public int PayoutId { get; set; }
    public int PayoutHeadId { get; set; }
    public decimal DueAmount { get; set; }
    public decimal TaxDeduction { get; set; }
    public decimal NetAmount { get; set; }

    /// <summary>Calc input snapshot (km, days, bookings, revenue...) for audit.</summary>
    public decimal? BasisValue { get; set; }

    [StringLength(20)]
    public string? BasisUnit { get; set; }

    [StringLength(300)]
    public string? Remark { get; set; }

    public virtual VehiclePayout Payout { get; set; } = null!;
    public virtual VehiclePayoutHead PayoutHead { get; set; } = null!;
}

using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;

namespace TMS.DomainEntities;

/// <summary>
/// Trip sheet ledger for one driver-vehicle duty period. Created as a shell at
/// trip start; meter readings + lines are entered at trip end and employee-approved
/// before payout inputs count them. TravelDistance is server-computed (Till − From).
/// </summary>
public class TripSheet : OrgEntityAudit
{
    public int Id { get; set; }

    [StringLength(50)]
    public string TrackerNo { get; set; } = null!;

    public Guid DriverId { get; set; }
    public int VehicleId { get; set; }
    public int OperatorId { get; set; }
    public decimal TravelCharges { get; set; }
    public DateTimeOffset FromDate { get; set; }
    public DateTimeOffset TillDate { get; set; }
    public double FromMeterReading { get; set; }
    public double TillMeterReading { get; set; }

    /// <summary>Server-computed = TillMeterReading − FromMeterReading. Never client-supplied.</summary>
    public double TravelDistance { get; set; }

    public virtual Driver Driver { get; set; } = null!;
    public virtual Vehicle Vehicle { get; set; } = null!;
    public virtual RideServiceProvider Operator { get; set; } = null!;
    public virtual ICollection<TripSheetLine> Lines { get; set; } = new List<TripSheetLine>();

    public decimal NetReceipt() => Lines.Where(r => r.TripSheetLineHead.IsBookingReceipt).Sum(r => r.Amount);
}

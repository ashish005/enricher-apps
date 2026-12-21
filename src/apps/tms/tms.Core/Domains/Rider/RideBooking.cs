using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

namespace TMS.DomainEntities;

/// <summary>
/// Scheduled ride/travel booking created by rider (self-serve) or staff. Booking
/// precedes driver/vehicle assignment: TripSheetId stays null until staff trip-start
/// creates the skeleton sheet (Phase 6.2 lifecycle). No status enum — lifecycle is
/// implicit (created → skeleton linked → TripSheet approved = completed).
/// </summary>
public class RideBooking : OrgEntityAudit
{
    public int Id { get; set; }
    public Guid RiderId { get; set; }
    public Guid? CustomerId { get; set; }
    public int? ParentId { get; set; }
    public int BookingTypeId { get; set; }

    /// <summary>Linked trip sheet; null until trip-start skeleton creation.</summary>
    public int? TripSheetId { get; set; }

    public DateTimeOffset BookingDate { get; set; }
    public DateTimeOffset TravelDateFrom { get; set; }
    public DateTimeOffset TravelDateTo { get; set; }

    [StringLength(300)]
    public string LocationFrom { get; set; } = null!;

    [StringLength(300)]
    public string LocationTo { get; set; } = null!;

    public double TravelDistance { get; set; }
    public bool IncludeRoundTrip { get; set; }

    public virtual Rider Rider { get; set; } = null!;

    [ForeignKey("CustomerId")]
    public virtual Customer? Customer { get; set; }

    public virtual RideBooking? Parent { get; set; }
    public virtual RideBookingType BookingType { get; set; } = null!;
    public virtual TripSheet? TripSheet { get; set; }
    public virtual ICollection<RideBooking> RideShare { get; set; } = new List<RideBooking>();
}

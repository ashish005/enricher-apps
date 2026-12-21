using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;
using TMS.Enums;

namespace TMS.DomainEntities.Rental;

/// <summary>
/// Canonical booking that can be fulfilled as a rental agreement or a ride.
/// Decouples the booking intent from the downstream fulfilment entity so the
/// same booking flow serves rentals, leases, and rides. One row per booking.
/// </summary>
public class Booking : OrgBranchEntityAudit
{
    public int Id { get; set; }

    /// <summary>Human-readable booking reference (e.g., BK-2026-1001).</summary>
    [StringLength(20)]
    public string BookingRef { get; set; } = null!;

    /// <summary>External idempotency key supplied by the caller/channel.</summary>
    [StringLength(100)]
    public string? IdempotencyKey { get; set; }

    public Guid RiderId { get; set; }
    public Guid? CustomerId { get; set; }
    public int BookingTypeId { get; set; }

    /// <summary>Vehicle allotted to this booking (null until assigned).</summary>
    public int? VehicleId { get; set; }

    /// <summary>Rental agreement created from this booking (rent/lease fulfilment).</summary>
    public int? RentalAgreementId { get; set; }

    /// <summary>Ride booking created from this booking (ride fulfilment).</summary>
    public int? RideBookingId { get; set; }

    public BookingStatus Status { get; set; } = BookingStatus.Pending;

    [StringLength(300)]
    public string? LocationFrom { get; set; }

    [StringLength(300)]
    public string? LocationTo { get; set; }

    public DateTimeOffset BookingDate { get; set; }
    public DateTimeOffset? StartAt { get; set; }
    public DateTimeOffset? EndAt { get; set; }

    public int? PickupLocationId { get; set; }
    public int? DropoffLocationId { get; set; }

    public double TravelDistance { get; set; }
    public bool IsRoundTrip { get; set; }

    public decimal Amount { get; set; }

    [StringLength(3)]
    public string CurrencyCode { get; set; } = null!;

    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

    [StringLength(50)]
    public string? ConfirmationCode { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    /// <summary>Channel that originated the booking (app, web, agent, api).</summary>
    [StringLength(50)]
    public string? SourceChannel { get; set; }

    /// <summary>Source reference from the originating channel (for reconciliation).</summary>
    [StringLength(100)]
    public string? SourceReference { get; set; }

    // Navigation
    [ForeignKey("RiderId")]
    public virtual Rider Renter { get; set; } = null!;

    [ForeignKey("CustomerId")]
    public virtual Customer? Customer { get; set; }

    [ForeignKey("BookingTypeId")]
    public virtual RideBookingType BookingType { get; set; } = null!;

    [ForeignKey("VehicleId")]
    public virtual RentalVehicle? Vehicle { get; set; }

    [ForeignKey("RentalAgreementId")]
    public virtual RentalAgreement? RentalAgreement { get; set; }

    [ForeignKey("RideBookingId")]
    public virtual RideBooking? RideBooking { get; set; }

    [ForeignKey("PickupLocationId")]
    public virtual ServiceLocation? PickupLocation { get; set; }

    [ForeignKey("DropoffLocationId")]
    public virtual ServiceLocation? DropoffLocation { get; set; }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;

namespace TMS.DomainEntities.Rental;

/// <summary>
/// Structured record of a vehicle exchange within a rental agreement. Replaces
/// the unstructured ExchangeHistory JSON blob so exchanges are queryable and
/// auditable, with damage condition captured at swap time.
/// </summary>
public class VehicleExchange : OrgBranchEntityAudit
{
    public int Id { get; set; }

    /// <summary>Human-readable exchange reference (e.g., EX-2026-1001).</summary>
    [StringLength(20)]
    public string ExchangeRef { get; set; } = null!;

    public int AgreementId { get; set; }
    public Guid RenterId { get; set; }

    /// <summary>Vehicle being taken out of service.</summary>
    public int FromVehicleId { get; set; }

    /// <summary>Vehicle being put into service.</summary>
    public int ToVehicleId { get; set; }

    /// <summary>Reason for the exchange (breakdown, damage, upgrade, etc.).</summary>
    [StringLength(200)]
    public string Reason { get; set; } = null!;

    public DateTimeOffset ExchangedAt { get; set; }

    /// <summary>Odometer reading of the vehicle being removed.</summary>
    public int? FromOdometerKm { get; set; }

    /// <summary>Odometer reading of the vehicle being issued.</summary>
    public int? ToOdometerKm { get; set; }

    /// <summary>Condition of the vehicle being removed.</summary>
    [StringLength(500)]
    public string? FromConditionNotes { get; set; }

    /// <summary>Condition of the vehicle being issued.</summary>
    [StringLength(500)]
    public string? ToConditionNotes { get; set; }

    /// <summary>Photo URLs of both vehicles at swap (JSON array).</summary>
    public string? Photos { get; set; }

    /// <summary>Whether a new damage record was raised for the removed vehicle.</summary>
    public bool DamageRaised { get; set; }

    // Navigation
    [ForeignKey("AgreementId")]
    public virtual RentalAgreement Agreement { get; set; } = null!;

    [ForeignKey("RenterId")]
    public virtual Rider Renter { get; set; } = null!;

    [ForeignKey("FromVehicleId")]
    public virtual RentalVehicle FromVehicle { get; set; } = null!;

    [ForeignKey("ToVehicleId")]
    public virtual RentalVehicle ToVehicle { get; set; } = null!;
}

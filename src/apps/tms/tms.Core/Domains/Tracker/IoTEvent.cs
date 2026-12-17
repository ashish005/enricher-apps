using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Core;
using TMS.DomainEntities.Rental;
using TMS.Enums;

namespace TMS.DomainEntities.Tracker;

/// <summary>
/// Structured IoT event reported by a connected vehicle/device. Replaces the
/// unstructured IoTEvents JSON blob on RentalAgreement so events can be queried,
/// replayed, and correlated with worker actions.
/// </summary>
public class IoTEvent : OrgBranchEntityAudit
{
    public int Id { get; set; }

    /// <summary>External event id from the IoT platform (idempotency key).</summary>
    [StringLength(100)]
    public string EventRef { get; set; } = null!;

    public int? VehicleId { get; set; }

    [StringLength(50)]
    public string? IotDeviceId { get; set; }

    public IoTEventType EventType { get; set; }

    /// <summary>Serialised event payload from the device/gateway.</summary>
    public string EventData { get; set; } = string.Empty;

    public DateTimeOffset ReceivedAt { get; set; }
    public DateTimeOffset? ProcessedAt { get; set; }

    /// <summary>Whether the event has been fully handled by workers.</summary>
    public bool IsProcessed { get; set; }

    /// <summary>Correlation id linking to the agreement/trip that originated it.</summary>
    [StringLength(100)]
    public string? CorrelationId { get; set; }

    /// <summary>Worker/action that handled the event.</summary>
    [StringLength(100)]
    public string? HandledBy { get; set; }

    // Navigation
    [ForeignKey("VehicleId")]
    public virtual RentalVehicle? Vehicle { get; set; }
}

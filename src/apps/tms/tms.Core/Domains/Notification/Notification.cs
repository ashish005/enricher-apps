using System.ComponentModel.DataAnnotations;
using Shared.Core.Domains;
using TMS.Enums;

namespace TMS.DomainEntities;

/// <summary>
/// Generalized notification (Phase 2d): one row per recipient/event across rider,
/// driver, and employee-subject audiences. RecipientRef stores the subject (employee/
/// rider login) or fleet-row id per RecipientKind. The in-app row is the record of
/// truth; external delivery (SMS/email/push) is attempted by the dispatch worker and
/// reaches a terminal Failed state after the configured attempt cap.
/// </summary>
public class Notification : OrgBranchEntityAudit
{
    public int Id { get; set; }

    public RecipientKind RecipientKind { get; set; }

    /// <summary>Subject or fleet-row id of the recipient, per RecipientKind.</summary>
    [StringLength(200)]
    public string RecipientRef { get; set; } = null!;

    public NotificationChannel Channel { get; set; } = NotificationChannel.App;
    public NotificationType Type { get; set; } = NotificationType.General;

    [StringLength(200)]
    public string Title { get; set; } = null!;

    [StringLength(1000)]
    public string Message { get; set; } = null!;

    public bool IsRead { get; set; }
    public DateTimeOffset? ReadAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public NotificationDeliveryStatus DeliveryStatus { get; set; } = NotificationDeliveryStatus.Pending;
    public DateTimeOffset? DeliveredAt { get; set; }
    public int DeliveryAttempts { get; set; }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Shared.Core;
using Shared.Infra;
using TMS.DomainEntities;
using TMS.Enums;
using TMS.Infra.Persistence;


namespace TMS.BAL.Services;

/// <summary>
/// Notification creation (Phase 6d). RecipientRef convention: Rider → rider Guid,
/// Driver → driver Guid, EmployeeSubject → enricher-ai-extension subject.
/// Branch-scoped rows; OrgUnitId is set explicitly so worker (system) context works.
/// </summary>
public interface INotificationService
{
    Task CreateAsync(Guid orgUnitId, Guid orgBranchId, RecipientKind kind, string recipientRef,
        NotificationType type, string title, string message, CancellationToken ct = default);

    /// <summary>Creates the notification only when no identical title was already sent to the recipient today (branch zone).</summary>
    Task<bool> CreateOncePerDayAsync(Guid orgUnitId, Guid orgBranchId, string? timeZoneId, RecipientKind kind, string recipientRef,
        NotificationType type, string title, string message, CancellationToken ct = default);
}

public sealed class NotificationService(AppDbContext db, ITenantContext tenant) : INotificationService
{
    public async Task CreateAsync(Guid orgUnitId, Guid orgBranchId, RecipientKind kind, string recipientRef,
        NotificationType type, string title, string message, CancellationToken ct = default)
    {
        db.Notifications.Add(new Notification
        {
            OrgUnitId = orgUnitId,
            OrgBranchId = orgBranchId,
            RecipientKind = kind,
            RecipientRef = recipientRef,
            Channel = NotificationChannel.App,
            Type = type,
            Title = title,
            Message = message,
            CreatedAt = DateTimeOffset.UtcNow,
            DeliveryStatus = NotificationDeliveryStatus.Pending,
        });
        _ = tenant; // audit stamping handled by interceptor; explicit ids above satisfy worker context
        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> CreateOncePerDayAsync(Guid orgUnitId, Guid orgBranchId, string? timeZoneId, RecipientKind kind, string recipientRef,
        NotificationType type, string title, string message, CancellationToken ct = default)
    {
        var today = BranchCalendar.Today(timeZoneId);
        var alreadySent = await db.Notifications.AsNoTracking().AnyAsync(n =>
            n.OrgUnitId == orgUnitId && n.OrgBranchId == orgBranchId
            && n.RecipientKind == kind && n.RecipientRef == recipientRef && n.Title == title, ct);
        if (alreadySent)
        {
            var sentToday = await db.Notifications.AsNoTracking()
                .Where(n => n.OrgUnitId == orgUnitId && n.OrgBranchId == orgBranchId
                    && n.RecipientKind == kind && n.RecipientRef == recipientRef && n.Title == title)
                .Select(n => n.CreatedAt)
                .ToListAsync(ct);
            if (sentToday.Any(created => BranchCalendar.ZonedDate(created, timeZoneId) == today))
                return false;
        }

        await CreateAsync(orgUnitId, orgBranchId, kind, recipientRef, type, title, message, ct);
        return true;
    }
}

/// <summary>
/// Delivery dispatch (Phase 6d): in-app rows deliver immediately; external channels
/// (SMS/email/push) have no provider wired yet, so attempts exhaust to terminal
/// Failed after <c>Notification__MaxAttempts</c> (in-app row remains the record).
/// </summary>
public interface INotificationDeliveryService
{
    Task ProcessBranchAsync(OrgBranch branch, CancellationToken ct = default);
}

public sealed class NotificationDeliveryService(
    AppDbContext db, IConfiguration configuration, ILogger<NotificationDeliveryService> logger)
    : INotificationDeliveryService
{
    public async Task ProcessBranchAsync(OrgBranch branch, CancellationToken ct = default)
    {
        var maxAttempts = Math.Max(1, configuration.GetValue("Notification:MaxAttempts", 3));
        var pending = await db.Notifications
            .Where(n => n.OrgUnitId == branch.OrgUnitIdRef && n.OrgBranchId == branch.OrgBranchIdRef
                && n.DeliveryStatus == NotificationDeliveryStatus.Pending && !n.IsDeleted)
            .ToListAsync(ct);

        foreach (var notification in pending)
        {
            try
            {
                notification.DeliveryAttempts++;
                if (notification.Channel == NotificationChannel.App)
                {
                    notification.DeliveryStatus = NotificationDeliveryStatus.Delivered;
                    notification.DeliveredAt = DateTimeOffset.UtcNow;
                }
                else if (notification.DeliveryAttempts >= maxAttempts)
                {
                    notification.DeliveryStatus = NotificationDeliveryStatus.Failed;
                    logger.LogWarning("Notification {NotificationId} ({Channel}) terminally failed after {Attempts} attempts; in-app row retained",
                        notification.Id, notification.Channel, notification.DeliveryAttempts);
                }

                await db.SaveChangesAsync(ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Notification delivery failed for {NotificationId}", notification.Id);
                db.ChangeTracker.Clear();
            }
        }
    }
}

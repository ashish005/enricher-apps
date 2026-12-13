using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.Infra;
using TMS.DomainEntities;
using TMS.Enums;
using Tms.Infra.Persistence;

namespace Tms.Api.Controllers;

/// <summary>
/// Employee's own notifications (inspection due/repair, payout and sync alerts).
/// Read + mark-read only; rows are created by BAL services/workers.
/// </summary>
[ApiController]
[Route("api/notifications")]
public class NotificationsController(AppDbContext db, ITenantContext tenant) : ControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<List<Notification>>> GetMine(CancellationToken ct)
    {
        var subject = tenant.ExternalSubject;
        if (string.IsNullOrWhiteSpace(subject)) return Unauthorized("No subject in tenant context.");
        var mine = await db.Notifications.AsNoTracking()
            .Where(n => n.RecipientKind == RecipientKind.EmployeeSubject && n.RecipientRef == subject && !n.IsDeleted)
            .OrderByDescending(n => n.CreatedAt)
            .Take(100)
            .ToListAsync(ct);
        return Ok(mine);
    }

    [HttpPost("me/{id:int}/read")]
    public async Task<IActionResult> MarkRead(int id, CancellationToken ct)
    {
        var subject = tenant.ExternalSubject;
        if (string.IsNullOrWhiteSpace(subject)) return Unauthorized("No subject in tenant context.");
        var notification = await db.Notifications.FirstOrDefaultAsync(
            n => n.Id == id && n.RecipientKind == RecipientKind.EmployeeSubject && n.RecipientRef == subject, ct);
        if (notification is null) return NotFound();
        notification.IsRead = true;
        notification.ReadAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(ct);
        return NoContent();
    }
}

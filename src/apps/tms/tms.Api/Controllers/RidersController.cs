using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.Core;
using Shared.Infra;
using TMS.DomainEntities;
using TMS.DomainEntities.Rental;
using TMS.Enums;
using TMS.Infra.Persistence;

namespace TMS.Api.Controllers;

/// <summary>
/// Staff-side rider directory (KYC queue, agreement creation pickers). Row data is
/// tenant-scoped; permission-gated when role claims are present. Self-service rider
/// endpoints live in RiderAccountsController.
/// </summary>
[ApiController]
[Route("api/riders")]
public class RidersController(AppDbContext db, ITenantContextService tenantContextService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<object>> GetAll(
        [FromQuery] string? search, CancellationToken ct)
    {
        if (tenantContextService.ForbiddenAccess("TMS.riders.read"))
            return Forbid();

        var query = db.Riders.AsNoTracking()
            .Include(r => r.IdentityVerification)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(r =>
                r.Name.Contains(search) || r.MobileNo.Contains(search) || r.EmailId.Contains(search));
        }

        var riders = await query
            .OrderByDescending(r => r.RegistrationDate)
            .Take(200)
            .ToListAsync(ct);

        var pendingDocs = await db.VerificationDocuments.AsNoTracking()
            .Where(d => !d.IsDeleted && d.Status == VerificationDocumentStatus.Pending)
            .GroupBy(d => d.RenterId)
            .Select(g => new { RenterId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.RenterId, x => x.Count, ct);

        return Ok(riders.Select(r => new
        {
            r.Id,
            r.Name,
            r.MobileNo,
            r.EmailId,
            r.City,
            r.RegistrationDate,
            identityVerificationStatus = r.IdentityVerification?.Status,
            backgroundCheckDone = r.IdentityVerification?.BackgroundCheckDone ?? false,
            pendingDocuments = pendingDocs.GetValueOrDefault(r.Id),
        }));
    }
}

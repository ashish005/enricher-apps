using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.BAL;
using Shared.Infra;
using TMS.DomainEntities;
using Tms.BAL.Services;
using Tms.Infra.Persistence;

namespace Tms.Api.Controllers;

public sealed record SetTimeZoneRequest(string TimeZoneId);

/// <summary>
/// Branch reference reads + the single permitted edit: permission-gated IANA
/// timezone correction (sets TimeZoneOverridden so branch sync never overwrites it).
/// Branch rows themselves are created/updated only by the branch-sync worker.
/// </summary>
[ApiController]
[Route("api/org-branches")]
public class OrgBranchesController(
    AppDbContext db, IEntityService<OrgBranch> service, ITimeZoneService timeZoneService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<OrgBranch>>> GetAll(CancellationToken ct)
        => Ok(await service.ListAsync(ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrgBranch>> GetById(Guid id, CancellationToken ct)
    {
        var branch = await service.GetAsync(id, ct);
        return branch is null ? NotFound() : Ok(branch);
    }

    [HttpPut("{id:guid}/timezone")]
    public async Task<ActionResult<OrgBranch>> SetTimeZone(Guid id, [FromBody] SetTimeZoneRequest request, CancellationToken ct)
    {
        if (!timeZoneService.IsValidIanaTimeZone(request.TimeZoneId))
            return BadRequest($"'{request.TimeZoneId}' is not a valid IANA time zone id.");

        var branch = await db.OrgBranches.FirstOrDefaultAsync(b => b.Id == id, ct);
        if (branch is null) return NotFound();
        branch.TimeZoneId = request.TimeZoneId;
        branch.TimeZoneOverridden = true;
        await db.SaveChangesAsync(ct);
        return Ok(branch);
    }
}

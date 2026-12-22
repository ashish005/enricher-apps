using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TMS.DomainEntities;
using TMS.BAL.Services;
using TMS.Infra.Persistence;

namespace TMS.Api.Controllers;

/// <summary>
/// Trip-sheet ledger: staff trip-start (booking-linked or ad-hoc), trip-end
/// completion (server-computed distance; lines replace wholesale), and employee
/// line approval/rejection. Payout calculation only consumes Approved lines.
/// </summary>
[ApiController]
[Route("api/trip-sheets")]
public class TripSheetsController(AppDbContext db, ITripSheetService tripSheets) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TripSheet>>> GetAll(CancellationToken ct)
        => Ok(await db.TripSheets.AsNoTracking()
            .Include(s => s.Driver)
            .Include(s => s.Vehicle)
            .Include(s => s.Lines).ThenInclude(l => l.TripSheetLineHead)
            .Where(s => !s.IsDeleted)
            .OrderByDescending(s => s.Id)
            .Take(200)
            .ToListAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TripSheet>> GetById(int id, CancellationToken ct)
    {
        var sheet = await db.TripSheets.AsNoTracking()
            .Include(s => s.Driver)
            .Include(s => s.Vehicle)
            .Include(s => s.Lines).ThenInclude(l => l.TripSheetLineHead)
            .FirstOrDefaultAsync(s => s.Id == id && !s.IsDeleted, ct);
        return sheet is null ? NotFound() : Ok(sheet);
    }

    [HttpPost("start")]
    public async Task<ActionResult<TripSheet>> Start([FromBody] StartTripRequest request, CancellationToken ct)
    {
        try { return Ok(await tripSheets.StartAsync(request, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPost("{id:int}/complete")]
    public async Task<ActionResult<TripSheet>> Complete(int id, [FromBody] CompleteTripRequest request, CancellationToken ct)
    {
        try { return Ok(await tripSheets.CompleteAsync(id, request, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPost("lines/{lineId:int}/approve")]
    public async Task<ActionResult<TripSheetLine>> ApproveLine(int lineId, CancellationToken ct)
    {
        try { return Ok(await tripSheets.ApproveLineAsync(lineId, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPost("lines/{lineId:int}/reject")]
    public async Task<ActionResult<TripSheetLine>> RejectLine(int lineId, CancellationToken ct)
    {
        try { return Ok(await tripSheets.RejectLineAsync(lineId, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }
}

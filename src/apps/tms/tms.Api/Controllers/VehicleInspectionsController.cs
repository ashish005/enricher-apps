using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TMS.DomainEntities;
using Tms.BAL.Services;
using Tms.Infra.Persistence;

namespace Tms.Api.Controllers;

/// <summary>
/// Vehicle inspections: reads (with checklist details), creation from a worker-
/// generated schedule, and completion. Completion stamps the vehicle, creates
/// certifications for completed certificate heads, queues recurrence and notifies
/// on repair-required — all in BAL. Schedules themselves are worker-managed.
/// </summary>
[ApiController]
[Route("api/vehicle-inspections")]
public class VehicleInspectionsController(AppDbContext db, IInspectionService inspections) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<VehicleInspection>>> GetAll(CancellationToken ct)
        => Ok(await db.VehicleInspections.AsNoTracking().Include(i => i.Details)
            .Where(i => !i.IsDeleted)
            .OrderByDescending(i => i.Id)
            .Take(200)
            .ToListAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VehicleInspection>> GetById(int id, CancellationToken ct)
    {
        var inspection = await db.VehicleInspections.AsNoTracking().Include(i => i.Details)
            .FirstOrDefaultAsync(i => i.Id == id && !i.IsDeleted, ct);
        return inspection is null ? NotFound() : Ok(inspection);
    }

    [HttpPost("from-schedule/{scheduleId:int}")]
    public async Task<ActionResult<VehicleInspection>> CreateFromSchedule(int scheduleId, CancellationToken ct)
    {
        try { return Ok(await inspections.CreateFromScheduleAsync(scheduleId, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPost("{id:int}/complete")]
    public async Task<ActionResult<VehicleInspection>> Complete(
        int id, [FromBody] CompleteInspectionRequest request, CancellationToken ct)
    {
        try { return Ok(await inspections.CompleteAsync(id, request, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }
}

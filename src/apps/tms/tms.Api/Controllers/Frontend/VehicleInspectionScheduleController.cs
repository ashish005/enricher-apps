using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services.Frontend;

namespace Tms.Api.Controllers.Frontend;

/// <summary>Vehicle inspection schedules grouped by vehicle+due date.</summary>
[ApiController]
[Route("api/VehicleInspectionSchedule")]
public class VehicleInspectionScheduleController(ITmsFrontendReadService read) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchParams q, CancellationToken ct)
        => Ok(await read.GetVehicleInspectionSchedulesAsync(q, ct));
}

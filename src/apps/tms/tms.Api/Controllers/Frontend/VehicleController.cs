using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services.Frontend;

namespace TMS.Api.Controllers.Frontend;

/// <summary>cavu vehicle grid + schedule-inspection endpoints (route names match the frontend resource strings).</summary>
[ApiController]
[Route("api/vehicle")]
public class VehicleController(ITmsFrontendReadService read, ITmsFrontendCommandService command) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchParams q, CancellationToken ct)
        => Ok(await read.GetVehiclesAsync(q, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] VehicleSaveReq req, CancellationToken ct)
        => ToResult(await command.SaveVehicleAsync(null, req, ct));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] VehicleSaveReq req, CancellationToken ct)
        => ToResult(await command.SaveVehicleAsync(id, req, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
        => await command.DeleteVehicleAsync(id, ct) ? NoContent() : NotFound();

    [HttpGet("{vehicleId:int}/schedule-inspection")]
    public async Task<IActionResult> GetScheduleInspection(int vehicleId, CancellationToken ct)
    {
        var result = await read.GetScheduleInspectionFormAsync(vehicleId, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost("{vehicleId:int}/schedule-inspection")]
    public async Task<IActionResult> SaveScheduleInspection(int vehicleId, [FromBody] ScheduleInspectionSaveReq req, CancellationToken ct)
        => ToResult(await command.SaveScheduleInspectionAsync(vehicleId, req, ct));

    internal static IActionResult ToResult(RequestResponse resp)
        => resp.IsSuccess ? new OkObjectResult(resp) : new BadRequestObjectResult(resp);
}

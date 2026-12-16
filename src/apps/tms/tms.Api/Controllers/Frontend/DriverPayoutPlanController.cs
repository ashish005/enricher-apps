using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services.Frontend;

namespace TMS.Api.Controllers.Frontend;

/// <summary>Driver payout plan grid + upsert.</summary>
[ApiController]
[Route("api/driverPayoutPlan")]
public class DriverPayoutPlanController(ITmsFrontendReadService read, ITmsFrontendCommandService command) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchParams q, CancellationToken ct)
        => Ok(await read.GetDriverPayoutPlansAsync(q, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DriverPayoutPlanSaveReq req, CancellationToken ct)
        => VehicleController.ToResult(await command.SaveDriverPayoutPlanAsync(null, req, ct));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] DriverPayoutPlanSaveReq req, CancellationToken ct)
        => VehicleController.ToResult(await command.SaveDriverPayoutPlanAsync(id, req, ct));
}

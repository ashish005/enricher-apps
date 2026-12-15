using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services.Frontend;

namespace Tms.Api.Controllers.Frontend;

/// <summary>Vehicle payout plan grid + upsert.</summary>
[ApiController]
[Route("api/vehiclePayoutPlan")]
public class VehiclePayoutPlanController(ITmsFrontendReadService read, ITmsFrontendCommandService command) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchParams q, CancellationToken ct)
        => Ok(await read.GetVehiclePayoutPlansAsync(q, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] VehiclePayoutPlanSaveReq req, CancellationToken ct)
        => VehicleController.ToResult(await command.SaveVehiclePayoutPlanAsync(null, req, ct));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] VehiclePayoutPlanSaveReq req, CancellationToken ct)
        => VehicleController.ToResult(await command.SaveVehiclePayoutPlanAsync(id, req, ct));
}

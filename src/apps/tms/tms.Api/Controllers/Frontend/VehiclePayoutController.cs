using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services.Frontend;

namespace Tms.Api.Controllers.Frontend;

/// <summary>Vehicle (owner) payout grid + payslip generation / payment dispatch.</summary>
[ApiController]
[Route("api/vehiclePayout")]
public class VehiclePayoutController(ITmsFrontendReadService read, ITmsFrontendCommandService command) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchParams q, CancellationToken ct)
        => Ok(await read.GetVehiclePayoutsAsync(q, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await read.GetVehiclePayoutAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("{id:int}/generate-payslip")]
    public async Task<IActionResult> GeneratePayslip(int id, CancellationToken ct)
        => VehicleController.ToResult(await command.GeneratePayslipAsync(true, id, ct));

    [HttpPost("{id:int}/payment")]
    public async Task<IActionResult> MakePayment(int id, CancellationToken ct)
        => VehicleController.ToResult(await command.MakePayoutPaymentAsync(true, id, ct));
}

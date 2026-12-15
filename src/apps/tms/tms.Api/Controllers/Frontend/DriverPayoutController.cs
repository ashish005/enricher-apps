using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services.Frontend;

namespace Tms.Api.Controllers.Frontend;

/// <summary>Driver payout grid + payslip generation / payment dispatch.</summary>
[ApiController]
[Route("api/driverPayout")]
public class DriverPayoutController(ITmsFrontendReadService read, ITmsFrontendCommandService command) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchParams q, CancellationToken ct)
        => Ok(await read.GetDriverPayoutsAsync(q, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await read.GetDriverPayoutAsync(id, ct);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("{id:int}/generate-payslip")]
    public async Task<IActionResult> GeneratePayslip(int id, CancellationToken ct)
        => VehicleController.ToResult(await command.GeneratePayslipAsync(false, id, ct));

    [HttpPost("{id:int}/payment")]
    public async Task<IActionResult> MakePayment(int id, CancellationToken ct)
        => VehicleController.ToResult(await command.MakePayoutPaymentAsync(false, id, ct));
}

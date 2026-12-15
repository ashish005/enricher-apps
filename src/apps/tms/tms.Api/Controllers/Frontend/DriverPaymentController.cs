using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services.Frontend;

namespace Tms.Api.Controllers.Frontend;

/// <summary>Paid driver payouts presented as driver payment vouchers.</summary>
[ApiController]
[Route("api/driverPayment")]
public class DriverPaymentController(ITmsFrontendReadService read) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchParams q, CancellationToken ct)
        => Ok(await read.GetDriverPaymentsAsync(q, ct));
}

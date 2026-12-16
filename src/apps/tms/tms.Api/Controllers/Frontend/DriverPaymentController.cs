using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services.Frontend;

namespace TMS.Api.Controllers.Frontend;

/// <summary>Paid driver payouts presented as driver payment vouchers.</summary>
[ApiController]
[Route("api/driverPayment")]
public class DriverPaymentController(ITmsFrontendReadService read) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchParams q, CancellationToken ct)
        => Ok(await read.GetDriverPaymentsAsync(q, ct));
}

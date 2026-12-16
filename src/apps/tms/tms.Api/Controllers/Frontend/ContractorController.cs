using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services.Frontend;

namespace TMS.Api.Controllers.Frontend;

/// <summary>cavu contractor grid (read-only) + contractor payment vouchers.</summary>
[ApiController]
[Route("api/contractor")]
public class ContractorController(ITmsFrontendReadService read) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchParams q, CancellationToken ct)
        => Ok(await read.GetContractorsAsync(q, ct));
}

/// <summary>Paid vehicle payouts presented as contractor payment vouchers.</summary>
[ApiController]
[Route("api/contractorPayment")]
public class ContractorPaymentController(ITmsFrontendReadService read) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchParams q, CancellationToken ct)
        => Ok(await read.GetContractorPaymentsAsync(q, ct));
}

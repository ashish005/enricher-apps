using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services.Frontend;

namespace Tms.Api.Controllers.Frontend;

/// <summary>Composite lookups consumed by the cavu forms (GET {endpoint}/{apiVersion}).</summary>
[ApiController]
public abstract class FrontendLookupController(ITmsFrontendReadService read) : ControllerBase
{
    protected ITmsFrontendReadService Read { get; } = read;

    protected async Task<IActionResult> Lookup(Func<CancellationToken, Task<RequestResponse>> get, CancellationToken ct)
    {
        var result = await get(ct);
        return result.IsSuccess ? Ok(result) : StatusCode(500, result);
    }
}

[ApiController]
[Route("api/VehicleLookup")]
public class VehicleLookupController(ITmsFrontendReadService read) : FrontendLookupController(read)
{
    [HttpGet("{version}")]
    public Task<IActionResult> Get(string version, CancellationToken ct)
        => Lookup(c => Read.GetVehicleLookupAsync(c), ct);
}

[ApiController]
[Route("api/driverLookup")]
public class DriverLookupController(ITmsFrontendReadService read) : FrontendLookupController(read)
{
    [HttpGet("{version}")]
    public Task<IActionResult> Get(string version, CancellationToken ct)
        => Lookup(c => Read.GetDriverLookupAsync(c), ct);
}

[ApiController]
[Route("api/trackerLookup")]
public class TrackerLookupController(ITmsFrontendReadService read) : FrontendLookupController(read)
{
    [HttpGet("{version}")]
    public Task<IActionResult> Get(string version, CancellationToken ct)
        => Lookup(c => Read.GetTrackerLookupAsync(c), ct);
}

[ApiController]
[Route("api/payoutPlanLookup")]
public class PayoutPlanLookupController(ITmsFrontendReadService read) : FrontendLookupController(read)
{
    [HttpGet("{version}")]
    public Task<IActionResult> Get(string version, CancellationToken ct)
        => Lookup(c => Read.GetPayoutPlanLookupAsync(c), ct);
}

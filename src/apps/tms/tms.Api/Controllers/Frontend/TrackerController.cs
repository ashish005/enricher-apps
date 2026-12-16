using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services.Frontend;

namespace TMS.Api.Controllers.Frontend;

/// <summary>Trip sheets presented as the cavu tracker grid.</summary>
[ApiController]
[Route("api/tracker")]
public class TrackerController(ITmsFrontendReadService read) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchParams q, CancellationToken ct)
        => Ok(await read.GetTrackersAsync(q, ct));
}

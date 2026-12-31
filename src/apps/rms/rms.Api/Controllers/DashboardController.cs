using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BAL.Services;
using Shared.Infra;
using Shared.App.Authorization;

namespace Rms.Api.Controllers;

[ApiController]
[Route("api/rms/dashboard")]
[TenantAuthorize("RMS.projects.read")]
public sealed class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<IActionResult> Summary(CancellationToken ct)
    {
        return Ok(await dashboardService.GetSummary(ct));
    }

    [HttpGet("recent")]
    public async Task<IActionResult> Recent([FromQuery] int take = 10, CancellationToken ct = default)
    {
        return Ok(await dashboardService.GetRecentProjects(take, ct));
    }
}

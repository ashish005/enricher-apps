using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BAL.Services;
using Shared.Infra;

namespace Rms.Api.Controllers;

[ApiController]
[Route("api/rms/dashboard")]
[Authorize]
public sealed class DashboardController(IDashboardService dashboardService, ITenantContextService tenantContextService) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<IActionResult> Summary(CancellationToken ct)
    {
        if (tenantContextService.ForbiddenAccess("RMS.projects.read"))
            return Forbid();
        return Ok(await dashboardService.GetSummary(ct));
    }

    [HttpGet("recent")]
    public async Task<IActionResult> Recent([FromQuery] int take = 10, CancellationToken ct = default)
    {
        if (tenantContextService.ForbiddenAccess("RMS.projects.read"))
            return Forbid();
        return Ok(await dashboardService.GetRecentProjects(take, ct));
    }
}

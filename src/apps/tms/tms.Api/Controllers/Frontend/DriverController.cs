using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services.Frontend;

namespace Tms.Api.Controllers.Frontend;

/// <summary>cavu driver grid endpoints.</summary>
[ApiController]
[Route("api/driver")]
public class DriverController(ITmsFrontendReadService read, ITmsFrontendCommandService command) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchParams q, CancellationToken ct)
        => Ok(await read.GetDriversAsync(q, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] DriverSaveReq req, CancellationToken ct)
        => VehicleController.ToResult(await command.SaveDriverAsync(null, req, ct));

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] DriverSaveReq req, CancellationToken ct)
        => VehicleController.ToResult(await command.SaveDriverAsync(id, req, ct));

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => await command.DeleteDriverAsync(id, ct) ? NoContent() : NotFound();
}

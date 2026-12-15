using Microsoft.AspNetCore.Mvc;
using Tms.BAL.Services.Frontend;

namespace Tms.Api.Controllers.Frontend;

/// <summary>Vehicle inspections: paged grid (vehicleId/tillDate filters) + create/complete.</summary>
[ApiController]
[Route("api/VehicleInspection")]
public class VehicleInspectionController(ITmsFrontendReadService read, ITmsFrontendCommandService command) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] SearchParams q, CancellationToken ct)
        => Ok(await read.GetVehicleInspectionsAsync(q, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] InspectionSaveReq req, CancellationToken ct)
        => VehicleController.ToResult(await command.SaveVehicleInspectionAsync(req, ct));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] InspectionSaveReq req, CancellationToken ct)
    {
        req.Id = id;
        return VehicleController.ToResult(await command.SaveVehicleInspectionAsync(req, ct));
    }
}

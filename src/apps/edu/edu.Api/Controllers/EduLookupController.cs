using Edu.BAL.Services;
using Microsoft.AspNetCore.Mvc;
using Shared.App;

namespace Edu.Api.Controllers;

[Route("api/lookup")]
[ApiController]
public class EduLookupController(ILookupService lookup) : ControllerBase
{
    [HttpGet("fee-plan/{version}")]
    public async Task<IActionResult> GetFeePlanLookup(string version, CancellationToken ct)
        => Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Data = await lookup.GetFeePlanLookup(version) });

    [HttpGet("fee-master/{version}")]
    public async Task<IActionResult> GetFeeMasterLookup(string version, CancellationToken ct)
        => Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Data = await lookup.GetFeeMasterLookup(version) });

    [HttpGet("fee/{version}")]
    public async Task<IActionResult> GetFeeLookup(string version, CancellationToken ct)
        => Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Data = await lookup.GetFeeLookup(version) });

    [HttpGet("org-batch/{orgBatchId}/{version}")]
    public async Task<IActionResult> GetOrgBatchLookup(int orgBatchId, string version, CancellationToken ct)
        => Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Data = await lookup.GetOrgBatchLookup(orgBatchId) });

    [HttpGet("batch-session/{version}")]
    public async Task<IActionResult> GetBatchSesssionLookup(string version, CancellationToken ct)
        => Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Data = await lookup.GetBatchSesssionLookup(version) });

    [HttpGet("course-master/{version}")]
    public async Task<IActionResult> GetCourseMasterLookup(string version, CancellationToken ct)
        => Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Data = await lookup.GetCourseMasterLookup(version) });

    [HttpGet("class-master/{version}")]
    public async Task<IActionResult> GetClassMasterLookup(string version, CancellationToken ct)
        => Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Data = await lookup.GetClassMasterLookup(version) });

    [HttpGet("student/{version}")]
    public async Task<IActionResult> GetStudentLookup(string version, CancellationToken ct)
        => Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Data = await lookup.GetStudentLookup(version) });

    // Resolver-compatible aliases matching the frontend lookup endpoints.

    [HttpGet("course-master-type/{version}")]
    public async Task<IActionResult> GetCourseMasterTypeLookup(string version, CancellationToken ct)
        => Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Data = await lookup.GetCourseMasterLookup(version) });

    [HttpGet("fee-master-type/{version}")]
    public async Task<IActionResult> GetFeeMasterTypeLookup(string version, CancellationToken ct)
        => Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Data = await lookup.GetFeeMasterLookup(version) });

    [HttpGet("fee-payment/{version}")]
    public async Task<IActionResult> GetFeePaymentLookup(string version, CancellationToken ct)
        => Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Data = await lookup.GetFeeMasterLookup(version) });

    [HttpGet("class/{version}")]
    public async Task<IActionResult> GetClassLookup(string version, CancellationToken ct)
        => Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Data = await lookup.GetClassMasterLookup(version) });

    [HttpGet("org-batch-session/{version}")]
    public async Task<IActionResult> GetOrgBatchSessionLookup(string version, CancellationToken ct)
        => Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Data = await lookup.GetBatchSesssionLookup(version) });

    [HttpGet("org-batch/{orgBatchId}")]
    public async Task<IActionResult> GetOrgBatchLookupById(int orgBatchId, CancellationToken ct)
        => Ok(new RequestResponse { IsSuccess = true, Message = "Loaded", Data = await lookup.GetOrgBatchLookup(orgBatchId) });
}

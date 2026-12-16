using Microsoft.AspNetCore.Mvc;
using TMS.BAL.Services;

namespace TMS.Api.Controllers;

public sealed record RejectDocumentRequest(string Reason);
public sealed record BackgroundCheckRequest(bool Done = true);

/// <summary>
/// Staff identity-verification actions per rider: status/documents read, document
/// verify/reject (rejection requires a reason and notifies the rider), and the
/// lease background-check flag. AllDocumentsVerified is recomputed in BAL after
/// every document decision and gates rental activation.
/// </summary>
[ApiController]
[Route("api/riders/{riderId:guid}/verification")]
public class VerificationController(IVerificationService verification) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<object>> Get(Guid riderId, CancellationToken ct)
    {
        var profile = await verification.GetForRiderAsync(riderId, ct);
        var documents = await verification.ListDocumentsAsync(riderId, ct);
        return Ok(new { verification = profile, documents });
    }

    [HttpPost("documents/{documentId:int}/verify")]
    public async Task<ActionResult<object>> VerifyDocument(int documentId, CancellationToken ct)
    {
        try { return Ok(await verification.VerifyDocumentAsync(documentId, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPost("documents/{documentId:int}/reject")]
    public async Task<ActionResult<object>> RejectDocument(
        int documentId, [FromBody] RejectDocumentRequest request, CancellationToken ct)
    {
        try { return Ok(await verification.RejectDocumentAsync(documentId, request.Reason, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }

    [HttpPost("background-check")]
    public async Task<ActionResult<object>> SetBackgroundCheck(Guid riderId, [FromBody] BackgroundCheckRequest request, CancellationToken ct)
    {
        try { return Ok(await verification.SetBackgroundCheckAsync(riderId, request.Done, ct)); }
        catch (InvalidOperationException ex) { return Conflict(ex.Message); }
    }
}

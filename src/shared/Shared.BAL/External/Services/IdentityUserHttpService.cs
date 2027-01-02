using System.Net;
using System.Text.Json;
using Shared.Infra.Http;
using Microsoft.Extensions.Logging;

public sealed class IdentityApiOptions : DownstreamApiOptions
{
    public const string SectionName = "ExternalApis:EnricherApi";
}

public sealed record IdentityUserResult(
    Guid UserId,
    string ExternalSubject,
    string Email,
    string UserName,
    bool IsActive,
    bool IsLoggedIn);

public sealed record CreateIdentityUserRequest
(
    Guid UserId,
    Guid UserBranchId,
    string UserName,
    string UserTypeCode,
    string Email,
    string DisplayName,
    Guid OrgUnitId,
    Guid OrgBranchId
);
public sealed record CreateIdentityUserResponse(bool IsSuccess, string Message, IdentityUserResponse Data);
public sealed record IdentityUserResponse(string Subject, bool Created);

/// <summary>
/// Service for Cavu.Web identity API calls. Uses one named HttpClient (BaseUrl from
/// IdentityApi__BaseUrl) and the shared authenticated client pipeline (token caching,
/// Bearer injection). One service = one base URL.
/// </summary>
public sealed class IdentityUserHttpService : DownstreamServiceBase
{
    private readonly ILogger<IdentityUserHttpService> _logger;
    public IdentityUserHttpService(IAuthenticatedHttpClient client, ILogger<IdentityUserHttpService> logger) : base(client)
    {
        _logger = logger;
    }

    /// <summary>
    /// Validates a user session via Cavu.Web identity API.
    /// Returns null when the user is not found or not logged in.
    /// </summary>
    public async Task<IdentityUserResult?> ValidateSessionAsync(string externalSubject, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(externalSubject))
        {
            return null;
        }

        var url = $"/api/v1/identity/validate?subject={Uri.EscapeDataString(externalSubject)}";
        return await ExecuteAsync(() => Client.GetAsync<IdentityUserResult>(url, ct), "GetIdentityUser", _logger, ct);
    }

    public async Task<CreateIdentityUserResponse?> CreateIdentityUser(CreateIdentityUserRequest req, CancellationToken ct = default)
    {
        return await ExecuteAsync(() => Client.PostAsync<CreateIdentityUserResponse>("api/user", req, ct), "CreateUser", _logger, ct);
    }
}

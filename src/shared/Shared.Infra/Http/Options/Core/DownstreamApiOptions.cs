namespace Shared.Infra.Http;

/// <summary>
/// Authentication flavor used when calling a downstream API.
/// </summary>
public enum DownstreamApiAuthType
{
    /// <summary>No outgoing authorization header.</summary>
    None,
    /// <summary>Cached OAuth 2.0 client-credentials bearer token (via <see cref="IAccessTokenProvider"/>).</summary>
    Bearer,
    /// <summary>Static API key injected as a header.</summary>
    ApiKey,
    /// <summary>Static bearer token injected as <c>Authorization: Bearer &lt;token&gt;</c>.</summary>
    StaticBearer
}

/// <summary>
/// Base configuration for any downstream API. One config section per downstream service.
/// Non-secret settings live here (appsettings.json); environment-specific values such as
/// <see cref="BaseUrl"/> and secret keys are supplied through the .env file, which overrides
/// appsettings.json at start-up.
/// Example in .env: ExternalApis__PaymentGateway__BaseUrl=https://api.stripe.com/
/// </summary>
public abstract class DownstreamApiOptions
{
    public string? BaseUrl { get; init; }
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);
    public bool RequiresAuthentication { get; init; } = true;
    public DownstreamApiAuthType AuthType { get; init; } = DownstreamApiAuthType.Bearer;
    public string? ApiKey { get; init; }
    public string? AuthHeaderName { get; init; } = "Authorization";
    /// <summary>
    /// When <see cref="AuthType"/> is <see cref="DownstreamApiAuthType.Bearer"/>, the
    /// <c>TokenAuthentication:{name}</c> section holding the OAuth client-credentials
    /// (Authority, ClientId, ClientSecret, Scope). Null defaults to <c>TokenAuthentication</c>
    /// (the single default identity server).
    /// </summary>
    public string? TokenAuthSection { get; init; }
    public IDictionary<string, string> DefaultHeaders { get; init; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
}

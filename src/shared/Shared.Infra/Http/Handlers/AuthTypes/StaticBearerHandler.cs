using System.Net.Http.Headers;

namespace Shared.Infra.Http.Handlers;

/// <summary>
/// Delegating handler that injects a static bearer token as <c>Authorization: Bearer &lt;token&gt;</c>
/// into outgoing requests, unless the caller already supplied an Authorization header.
/// </summary>
public sealed class StaticBearerHandler : DelegatingHandler
{
    private readonly string _token;

    public StaticBearerHandler(string token) => _token = token;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (request.Headers.Authorization is null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
        }

        return base.SendAsync(request, cancellationToken);
    }
}

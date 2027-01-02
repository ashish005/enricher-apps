using System.Net.Http.Headers;

namespace Shared.Infra.Http.Handlers;

/// <summary>
/// Delegating handler that injects a static API key into outgoing requests as a header,
/// unless the caller already supplied that header.
/// </summary>
public sealed class ApiKeyHandler : DelegatingHandler
{
    private readonly string _headerName;
    private readonly string _apiKey;

    public ApiKeyHandler(string headerName, string apiKey)
    {
        _headerName = headerName;
        _apiKey = apiKey;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!request.Headers.Contains(_headerName))
        {
            request.Headers.TryAddWithoutValidation(_headerName, _apiKey);
        }

        return base.SendAsync(request, cancellationToken);
    }
}

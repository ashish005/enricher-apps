namespace Shared.Infra.Http.Handlers;

/// <summary>
/// Delegating handler that applies default headers to every outgoing request.
/// Caller-supplied headers take precedence (existing values are not overwritten).
/// </summary>
public sealed class DefaultHeadersHandler : DelegatingHandler
{
    private readonly IEnumerable<KeyValuePair<string, string>> _headers;

    public DefaultHeadersHandler(IEnumerable<KeyValuePair<string, string>> headers) => _headers = headers;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        foreach (var (name, value) in _headers)
        {
            request.Headers.TryAddWithoutValidation(name, value);
        }

        return base.SendAsync(request, cancellationToken);
    }
}

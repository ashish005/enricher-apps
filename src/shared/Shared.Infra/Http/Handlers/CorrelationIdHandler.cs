using System.Diagnostics;
using Microsoft.AspNetCore.Http;

namespace Shared.Infra.Http.Handlers;

/// <summary>
/// Delegating handler that propagates a correlation ID from the incoming request
/// (via <see cref="IHttpContextAccessor"/>) to outgoing downstream calls as the
/// <c>X-Correlation-Id</c> header. Falls back to Activity.Current.Id or a new GUID.
/// </summary>
public sealed class CorrelationIdHandler(IHttpContextAccessor? httpContextAccessor) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        string correlationId = GetCorrelationId();
        if (!request.Headers.Contains("X-Correlation-Id"))
        {
            request.Headers.Add("X-Correlation-Id", correlationId);
        }

        var response = await base.SendAsync(request, cancellationToken).ConfigureAwait(false);

        // Echo the correlation ID on the response for client-side tracing.
        if (!response.Headers.Contains("X-Correlation-Id"))
        {
            response.Headers.Add("X-Correlation-Id", correlationId);
        }

        return response;
    }

    private string GetCorrelationId()
    {
        // Try Activity.Current first (OpenTelemetry / System.Diagnostics).
        var activityId = Activity.Current?.Id;
        if (!string.IsNullOrWhiteSpace(activityId))
        {
            return activityId;
        }

        // Try the incoming HTTP context (for API scenarios).
        var contextId = httpContextAccessor?.HttpContext?.TraceIdentifier;
        if (!string.IsNullOrWhiteSpace(contextId))
        {
            return contextId;
        }

        // Fallback to a new GUID.
        return Guid.NewGuid().ToString("N");
    }
}

using System.Net;

namespace Shared.Infra.Http;

/// <summary>
/// Typed exception thrown when a downstream API call fails.
/// Carries the HTTP status code, response body, and request URI for diagnostics.
/// </summary>
public sealed class DownstreamServiceException : Exception
{
    public HttpStatusCode StatusCode { get; }
    public string RequestUri { get; }
    public string? ResponseBody { get; }

    public DownstreamServiceException(HttpStatusCode statusCode, string requestUri, string? responseBody = null, Exception? innerException = null)
        : base($"Downstream API call failed: {(int)statusCode} {statusCode} for {requestUri}. Response: {responseBody}", innerException)
    {
        StatusCode = statusCode;
        RequestUri = requestUri;
        ResponseBody = responseBody;
    }
}

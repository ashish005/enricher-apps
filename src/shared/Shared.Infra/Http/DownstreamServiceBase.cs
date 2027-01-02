using System.Net;
using Microsoft.Extensions.Logging;

namespace Shared.Infra.Http;

/// <summary>
/// Marker interface for downstream API services. Each downstream API gets
/// its own service class implementing this interface.
/// </summary>
public interface IDownstreamApiService
{
}

/// <summary>
/// Abstract base for downstream API services. Provides the shared
/// <see cref="IAuthenticatedHttpClient"/> (token caching + Bearer injection)
/// and consistent error handling so each service only defines its API calls.
/// One concrete service per downstream API.
/// </summary>
public abstract class DownstreamServiceBase : IDownstreamApiService
{
    protected readonly IAuthenticatedHttpClient Client;

    protected DownstreamServiceBase(IAuthenticatedHttpClient client)
    {
        Client = client;
    }

    /// <summary>
    /// Executes a downstream API call with consistent error handling: client errors (4xx except 429)
    /// return default with a warning log; server errors / exceptions propagate as
    /// <see cref="DownstreamServiceException"/>. Reduces per-service try/catch boilerplate.
    /// </summary>
    protected async Task<T?> ExecuteAsync<T>(Func<Task<T>> call, string operationName, ILogger logger, CancellationToken ct = default)
    {
        try
        {
            return await call().ConfigureAwait(false);
        }
        catch (DownstreamServiceException ex) when (ex.StatusCode >= HttpStatusCode.BadRequest && ex.StatusCode < HttpStatusCode.InternalServerError && ex.StatusCode != (HttpStatusCode)429)
        {
            logger.LogWarning(ex, "Downstream call {Operation} failed with client error {StatusCode}", operationName, (int)ex.StatusCode);
            return default;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Downstream call {Operation} failed", operationName);
            throw;
        }
    }
}

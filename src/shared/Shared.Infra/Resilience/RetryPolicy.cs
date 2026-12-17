using System.Net.Http;

namespace Shared.Infra.Resilience;

/// <summary>
/// Retry with exponential backoff + jitter. Transient exceptions (HttpRequestException,
/// TaskCanceledException, CircuitBreakerOpenException) are retried; others propagate.
/// </summary>
public static class RetryPolicy
{
    /// <summary>Executes <paramref name="action"/>, retrying transient failures with backoff.</summary>
    public static async Task<T> ExecuteAsync<T>(
        Func<CancellationToken, Task<T>> action,
        int maxAttempts,
        TimeSpan baseDelay,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(action);
        var delay = baseDelay;
        var last = default(Exception?);

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                return await action(ct);
            }
            catch (Exception ex) when (IsTransient(ex))
            {
                last = ex;
                if (attempt == maxAttempts) break;
                await Task.Delay(NextDelay(delay), ct);
                delay = NextBackoff(delay);
            }
        }

        throw last ?? new InvalidOperationException("Retry policy exhausted without an exception.");
    }

    private static bool IsTransient(Exception ex)
    {
        return ex is HttpRequestException
            or TaskCanceledException
            or OperationCanceledException
            or CircuitBreakerOpenException;
    }

    private static TimeSpan NextBackoff(TimeSpan current)
        => TimeSpan.FromMilliseconds(Math.Min(current.TotalMilliseconds * 2, 30000));

    private static TimeSpan NextDelay(TimeSpan baseDelay)
        => TimeSpan.FromMilliseconds(baseDelay.TotalMilliseconds + Random.Shared.Next(0, (int)(baseDelay.TotalMilliseconds * 0.5)));
}

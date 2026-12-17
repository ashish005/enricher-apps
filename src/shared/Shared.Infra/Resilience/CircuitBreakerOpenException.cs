namespace Shared.Infra.Resilience;

/// <summary>Thrown when the circuit is Open and the call is short-circuited.</summary>
public sealed class CircuitBreakerOpenException : Exception
{
    public string Key { get; }
    public TimeSpan RetryAfter { get; }

    public CircuitBreakerOpenException(string key, TimeSpan retryAfter)
    {
        Key = key;
        RetryAfter = retryAfter;
    }

    public override string Message => $"Circuit breaker is open for '{Key}'. Retry after {RetryAfter:ss\\.ff}s.";
}

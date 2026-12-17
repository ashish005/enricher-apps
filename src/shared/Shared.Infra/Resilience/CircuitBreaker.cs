namespace Shared.Infra.Resilience;

/// <summary>Circuit-breaker state.</summary>
public enum CircuitBreakerState
{
    Closed,
    Open,
    HalfOpen
}

/// <summary>
/// Thread-safe circuit breaker. Tracks failures per resource key; trips Open after
/// <see cref="CircuitBreakerOptions.FailureThreshold"/> consecutive failures, stays
/// Open for <see cref="CircuitBreakerOptions.ResetTimeout"/>, then allows a single
/// trial call in HalfOpen before closing or re-tripping.
/// </summary>
public sealed class CircuitBreaker
{
    private readonly CircuitBreakerOptions _options;
    private readonly object _lock = new();

    // Per-key breaker state
    private readonly Dictionary<string, BreakerState> _breakers = new(StringComparer.OrdinalIgnoreCase);

    public CircuitBreaker(CircuitBreakerOptions? options = null) => _options = options ?? new CircuitBreakerOptions();

    /// <summary>Executes <paramref name="action"/> under circuit-breaker protection for <paramref name="key"/>.</summary>
    public async Task<T> ExecuteAsync<T>(Func<CancellationToken, Task<T>> action, string key, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(action);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        var state = GetOrCreate(key);

        lock (_lock)
        {
            if (state.State == CircuitBreakerState.Open)
            {
                if (DateTimeOffset.UtcNow >= state.OpenedAt.Add(_options.ResetTimeout))
                    state.State = CircuitBreakerState.HalfOpen;
                else
                    throw new CircuitBreakerOpenException(key, state.OpenedAt.Add(_options.ResetTimeout) - DateTimeOffset.UtcNow);
            }
        }

        T result;
        try
        {
            result = await action(ct);
        }
        catch (Exception ex) when (ex is not CircuitBreakerOpenException)
        {
            RecordFailure(key, state);
            throw;
        }

        RecordSuccess(key, state);
        return result;
    }

    private void RecordFailure(string key, BreakerState state)
    {
        lock (_lock)
        {
            state.Failures++;
            state.LastFailure = DateTimeOffset.UtcNow;
            if (state.Failures >= _options.FailureThreshold)
            {
                state.State = CircuitBreakerState.Open;
                state.OpenedAt = DateTimeOffset.UtcNow;
            }
        }
    }

    private void RecordSuccess(string key, BreakerState state)
    {
        lock (_lock)
        {
            state.Failures = 0;
            state.State = CircuitBreakerState.Closed;
        }
    }

    private BreakerState GetOrCreate(string key)
    {
        lock (_lock)
        {
            if (!_breakers.TryGetValue(key, out var state))
            {
                state = new BreakerState();
                _breakers[key] = state;
            }
            return state;
        }
    }

    private sealed class BreakerState
    {
        public CircuitBreakerState State { get; set; } = CircuitBreakerState.Closed;
        public int Failures { get; set; }
        public DateTimeOffset OpenedAt { get; set; }
        public DateTimeOffset LastFailure { get; set; }
    }
}

/// <summary>Configuration for the circuit breaker.</summary>
public sealed class CircuitBreakerOptions
{
    /// <summary>Consecutive failures before tripping Open.</summary>
    public int FailureThreshold { get; set; } = 5;

    /// <summary>How long the breaker stays Open before allowing a HalfOpen trial.</summary>
    public TimeSpan ResetTimeout { get; set; } = TimeSpan.FromSeconds(30);
}
// This prevents every worker from implementing its own broken infinite loop.
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Shared.Core;

namespace Shared.Worker;

public abstract class ResilientWorker(IServiceScopeFactory scopeFactory, ILogger logger, WorkerOptions? options = null) : BackgroundService
{
    protected readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly ILogger _logger = logger;
    private readonly WorkerOptions _options = options ?? new WorkerOptions();
    private readonly Random _jitter = new();
    private int _consecutiveFailures;
    private DateTimeOffset _lastSuccessfulRun = DateTimeOffset.MinValue;

    protected abstract string WorkerName { get; }
    protected abstract TimeSpan PollInterval { get; }
    protected virtual int BatchSize => 50;

    protected abstract Task ExecuteCycleAsync(IServiceProvider services, CancellationToken cancellationToken);

    // Optional hooks for subclasses
    protected virtual Task OnWorkerStartingAsync(CancellationToken ct) => Task.CompletedTask;
    protected virtual Task OnWorkerStoppingAsync(CancellationToken ct) => Task.CompletedTask;
    protected virtual Task OnCycleCompletedAsync(CancellationToken ct) => Task.CompletedTask;
    protected virtual Task OnCycleFailedAsync(Exception ex, CancellationToken ct) => Task.CompletedTask;

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("{Worker} stopping...", WorkerName);
        await OnWorkerStoppingAsync(cancellationToken);
        await base.StopAsync(cancellationToken);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("{Worker} started", WorkerName);

        try
        {
            await OnWorkerStartingAsync(stoppingToken);

            // Initial delay to let other services start
            if (_options.InitialDelay > TimeSpan.Zero)
            {
                await Task.Delay(_options.InitialDelay, stoppingToken);
            }

            while (!stoppingToken.IsCancellationRequested)
            {
                var cycleStart = DateTimeOffset.UtcNow;
                var success = false;
                Exception? lastError = null;

                try
                {
                    await using var scope = _scopeFactory.CreateAsyncScope();
                    await ExecuteCycleAsync(scope.ServiceProvider, stoppingToken);
                    success = true;
                    _consecutiveFailures = 0;
                    _lastSuccessfulRun = DateTimeOffset.UtcNow;
                    await OnCycleCompletedAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    _logger.LogInformation("{Worker} cancellation requested, shutting down", WorkerName);
                    break;
                }
                catch (Exception ex)
                {
                    lastError = ex;
                    _consecutiveFailures++;
                    _logger.LogError(ex, "{Worker} cycle failed (attempt {Attempt})", WorkerName, _consecutiveFailures);
                    await OnCycleFailedAsync(ex, stoppingToken);
                }

                if (stoppingToken.IsCancellationRequested) break;

                // Calculate delay with exponential backoff and jitter
                var delay = CalculateDelay(success, cycleStart);
                await Task.Delay(delay, stoppingToken);
            }
        }
        finally
        {
            _logger.LogInformation("{Worker} stopped", WorkerName);
        }
    }

    protected void InitializeWorkerBranchContext(IServiceProvider services, OrgBranch branch)
    {
        services.GetRequiredService<IWorkerSecurityContextBuilder>().InitializeWorkerBranchContext(branch);
    }


    private TimeSpan CalculateDelay(bool success, DateTimeOffset cycleStart)
    {
        if (success)
        {
            // Add jitter to prevent thundering herd
            var successJitterMs = _jitter.Next(0, _options.MaxJitterMs);
            return PollInterval + TimeSpan.FromMilliseconds(successJitterMs);
        }

        // Exponential backoff for failures
        var backoffMultiplier = Math.Min(
            Math.Pow(2, _consecutiveFailures),
            _options.MaxBackoffMultiplier
        );

        var baseDelay = TimeSpan.FromMilliseconds(
            Math.Min(PollInterval.TotalMilliseconds * backoffMultiplier, _options.MaxDelayMs)
        );

        // Add jitter to backoff
        var backoffJitterMs = _jitter.Next(0, _options.MaxJitterMs);
        return baseDelay + TimeSpan.FromMilliseconds(backoffJitterMs);
    }
}

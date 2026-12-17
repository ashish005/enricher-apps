using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Infra.Messaging;
using Shared.Infra.Messaging.Handlers;

namespace Shared.Worker;

/// <summary>
/// Extension to register the outbox processor and its hosted worker.
/// </summary>
public static class OutboxProcessorExtensions
{
    /// <summary>
    /// Registers a local (Background-route) outbox handler. Handlers are singletons —
    /// they receive the per-message scoped <see cref="IServiceProvider"/> and resolve
    /// scoped services themselves inside <see cref="IOutboxHandler.HandleAsync"/>.
    /// </summary>
    public static IServiceCollection AddOutboxHandler<THandler>(this IServiceCollection services)
        where THandler : class, IOutboxHandler
    {
        services.AddSingleton<THandler>();
        services.AddSingleton<IOutboxHandler>(sp => sp.GetRequiredService<THandler>());
        return services;
    }

    /// <summary>Starts the outbox drain loop (<see cref="OutboxPublisherWorker"/> → <see cref="IOutboxProcessor"/>).</summary>
    public static IServiceCollection AddOutboxProcessor(
        this IServiceCollection services, Action<OutboxProcessorOptions>? configure = null)
    {
        var options = new OutboxProcessorOptions();
        configure?.Invoke(options);

        services.AddSingleton(options);
        services.AddSingleton<IOutboxProcessor>(sp =>
        {
            var scopeFactory = sp.GetRequiredService<IServiceScopeFactory>();
            var logger = sp.GetRequiredService<ILogger<OutboxProcessor>>();
            var handlers = sp.GetServices<IOutboxHandler>();
            var publishers = sp.GetServices<IMessagePublisherProvider>();
            var workerIdentity = sp.GetRequiredService<WorkerIdentity>();
            return new OutboxProcessor(scopeFactory, logger, handlers, publishers, workerIdentity)
            {
                PollInterval = options.PollInterval,
                BatchSize = options.BatchSize,
                MaxRetries = options.MaxRetries,
                LeaseDuration = options.LeaseDuration,
                MaxConcurrency = options.MaxConcurrency,
                BaseRetryDelayMinutes = options.BaseRetryDelayMinutes
            };
        });
        services.AddHostedService<OutboxPublisherWorker>();

        return services;
    }
}

public class OutboxProcessorOptions
{
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(10);
    public int BatchSize { get; set; } = 20;
    public int MaxRetries { get; set; } = 5;
    public TimeSpan LeaseDuration { get; set; } = TimeSpan.FromMinutes(2);
    public int MaxConcurrency { get; set; } = 4;
    public int BaseRetryDelayMinutes { get; set; } = 1;
}

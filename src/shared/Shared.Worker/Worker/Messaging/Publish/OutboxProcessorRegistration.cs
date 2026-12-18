using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shared.Infra.Messaging;
using Shared.Infra.Messaging.Handlers;

namespace Shared.Worker;

/// <summary>
/// Extension to register the outbox processor as a hosted service.
/// Options are bound from configuration section "OutboxProcessor".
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

    /// <summary>Starts the outbox drain loop (<see cref="OutboxProcessor"/> as a hosted service).</summary>
    /// <exception cref="InvalidOperationException">Thrown if the outbox processor is already registered.</exception>
    public static IServiceCollection AddOutboxProcessor(
        this IServiceCollection services, IConfiguration configuration, Action<OutboxProcessorOptions>? configure = null)
    {
        var alreadyRegistered = services.Any(sd =>
            sd.ServiceType == typeof(IHostedService) &&
            sd.ImplementationType?.Name == nameof(OutboxProcessor));

        if (alreadyRegistered)
        {
            throw new InvalidOperationException(
                "OutboxProcessor is already registered. Call AddOutboxProcessor only once per application. " +
                "Multiple outbox processors would conflict on the same OutboxMessages table.");
        }

        var options = new OutboxProcessorOptions();
        configuration.GetSection("OutboxProcessor").Bind(options);
        configure?.Invoke(options);

        services.AddSingleton(options);

        services.AddHostedService(sp => new OutboxProcessor(
            sp.GetRequiredService<IServiceScopeFactory>(),
            sp.GetRequiredService<ILogger<OutboxProcessor>>(),
            sp.GetServices<IOutboxHandler>(),
            sp.GetServices<IMessagePublisherProvider>(),
            sp.GetRequiredService<WorkerIdentity>(),
            options,
            sp.GetService<WorkerOptions>()));

        return services;
    }
}

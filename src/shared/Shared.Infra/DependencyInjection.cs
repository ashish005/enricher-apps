using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shared.Infra;
using Shared.Infra.EnricherAi;
using Shared.Infra.Messaging;
using Shared.Infra.Messaging.Providers;
using Shared.Infra.Messaging.Providers.Aws;
using Shared.Infra.Messaging.Providers.Kafka;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Resilience;
using Shared.Infra.Services;
using Shared.Infra.Services.Abstraction;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    public static IServiceCollection RegisterSharedInfraServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<AppConfiguration>();
        services.AddMemoryCache();
        services.AddDistributedMemoryCache();

        services.RegistereInfraPersistenceServices(configuration);

        services.AddHttpContextAccessor();
        services.RegisterInfraHttpClients(configuration);  // Generic authenticated HTTP client (reusable by API and Worker)


        // Circuit breaker shared across all EnricherAiClient calls; trips when the
        // ai-extension is flaky so workers fail fast and degrade gracefully.
        var resilience = configuration.GetSection("Resilience").Get<CircuitBreakerOptions>() ?? new CircuitBreakerOptions();
        services.AddSingleton(new CircuitBreaker(resilience));

        services.AddResiliencePipeline("messaging",
            builder =>
            {
                builder
                    .AddRetry(new RetryStrategyOptions
                    {
                        MaxRetryAttempts = 5,
                        Delay = TimeSpan.FromSeconds(2),
                        BackoffType = DelayBackoffType.Exponential,
                        UseJitter = true
                    })
                    .AddCircuitBreaker(new CircuitBreakerStrategyOptions
                    {
                        FailureRatio = 0.5,
                        SamplingDuration = TimeSpan.FromSeconds(30),
                        MinimumThroughput = 20,
                        BreakDuration = TimeSpan.FromSeconds(15)
                    })
                    .AddTimeout(TimeSpan.FromSeconds(30));
            });

        // ---------- Messaging ----------
        var messaging = configuration.GetSection(MessagingOptions.SectionName).Get<MessagingOptions>() ?? new MessagingOptions();
        services.AddSingleton(Microsoft.Extensions.Options.Options.Create(messaging));
        services.AddSingleton(messaging);

        services.AddScoped<IMessageRouteResolver, DatabaseMessageRouteResolver>();
        services.AddScoped<IInboxStore, InboxStore>();
        services.AddScoped<IOutboxStore, OutboxStore>();

        services.AddScoped<IMessagePublisher, OutboxMessagePublisher>();

        // In-process bus — always available, selected only by explicit routes.
        services.AddSingleton<ChannelMessageBus>();
        services.AddSingleton<IMessagePublisherProvider>(sp => sp.GetRequiredService<ChannelMessageBus>());
        services.AddSingleton<IMessageConsumerProvider>(sp => sp.GetRequiredService<ChannelMessageBus>());

        if (messaging.Kafka.Enabled)
        {
            services.AddSingleton<KafkaPublisherProvider>();
            services.AddSingleton<IMessagePublisherProvider>(sp => sp.GetRequiredService<KafkaPublisherProvider>());
            services.AddSingleton<KafkaConsumerProvider>();
            services.AddSingleton<IMessageConsumerProvider>(sp => sp.GetRequiredService<KafkaConsumerProvider>());
        }

        if (messaging.Aws.Enabled)
        {
            services.AddSingleton<SnsPublisherProvider>();
            services.AddSingleton<IMessagePublisherProvider>(sp => sp.GetRequiredService<SnsPublisherProvider>());
            services.AddSingleton<SqsConsumerProvider>();
            services.AddSingleton<IMessageConsumerProvider>(sp => sp.GetRequiredService<SqsConsumerProvider>());
        }

        // Distributed lock service used by workers to serialize per-resource work
        // across replicas. Resolves IAppDbContext from the app's DI container.
        services.AddScoped<IDistributedLockService, DbDistributedLockService>();
        services.AddScoped<ITimeZoneService, TimeZoneService>();

        // Shared atomic branch-seeding orchestrator. Apps inject it and supply their
        // own data-seeding logic via the onSeed delegate.
        services.AddScoped<SeedHelper>();

        // ---------- Messaging ----------
        return services;
    }
}

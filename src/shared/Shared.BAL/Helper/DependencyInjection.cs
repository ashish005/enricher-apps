using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;
using Shared.Infra;
using Shared.Infra.Messaging;
using Shared.Infra.Messaging.Providers;
using Shared.Infra.Messaging.Providers.Aws;
using Shared.Infra.Messaging.Providers.Kafka;
using Shared.Core;
using Shared.Infra.Persistence.DbContext;
using Shared.Infra.Services;
using Shared.Infra.Services.Abstraction;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    public static IServiceCollection RegisterSharedHelperServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Shared atomic branch-seeding orchestrator. Apps inject it and supply their
        // own data-seeding logic via the onSeed delegate.
        services.AddScoped<SeedHelper>();
        return services;
    }
}

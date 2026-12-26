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
    public static IServiceCollection RegisterSharedBalServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDistributedMemoryCache();
        services.RegisterSharedInfraServices(configuration);
        return services;
    }
}

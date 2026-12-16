using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infra;
using Shared.Infra.EnricherAi;
using Shared.Infra.Services;

namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    public static IServiceCollection RegisterSharedInfraServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ITimeZoneService, TimeZoneService>();
        services.AddScoped<IOutboxMessageWriter, OutboxMessageWriter>();
        services.AddScoped<IEnricherAiClient, EnricherAiClient>();
        return services;
    }
}
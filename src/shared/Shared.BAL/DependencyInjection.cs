using Microsoft.Extensions.Configuration;
using Shared.Infra;
using Shared.BAL.Services;
namespace Microsoft.Extensions.DependencyInjection;

public static partial class DependencyInjection
{
    public static IServiceCollection RegisterSharedBalServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.RegisterSharedInfraServices(configuration);

        services.RegisterExternalHttpServices(configuration);

        services.RegisterSharedHelperServices(configuration);

        services.AddScoped<IInboxProcessor, InboxProcessor>();
        services.AddScoped<IMessageSecurityContextBuilder, MessageSecurityContextBuilder>();
        return services;
    }
}

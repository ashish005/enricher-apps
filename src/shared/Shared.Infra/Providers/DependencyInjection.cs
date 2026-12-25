using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shared.Infra.Providers;

namespace Microsoft.Extensions.DependencyInjection;

public static class PlatformProviderDependencyInjection
{
    public static IServiceCollection AddPlatformProviders(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<PlatformOptions>(options => configuration.GetSection("Edu:Platform").Bind(options));

        services.AddSingleton<IProviderSecretStore, ConfigurationProviderSecretStore>();

        services.AddSingleton<NullPaymentProvider>();
        services.AddSingleton<IPaymentProvider>(sp => sp.GetRequiredService<NullPaymentProvider>());
        services.AddSingleton<IProvider>(sp => sp.GetRequiredService<NullPaymentProvider>());

        services.AddSingleton<NullNotificationProvider>();
        services.AddSingleton<INotificationProvider>(sp => sp.GetRequiredService<NullNotificationProvider>());
        services.AddSingleton<IProvider>(sp => sp.GetRequiredService<NullNotificationProvider>());

        services.AddSingleton<NullAccountingProvider>();
        services.AddSingleton<IAccountingProvider>(sp => sp.GetRequiredService<NullAccountingProvider>());
        services.AddSingleton<IProvider>(sp => sp.GetRequiredService<NullAccountingProvider>());

        services.AddSingleton<NullIdentityProvider>();
        services.AddSingleton<IIdentityProvider>(sp => sp.GetRequiredService<NullIdentityProvider>());
        services.AddSingleton<IProvider>(sp => sp.GetRequiredService<NullIdentityProvider>());

        services.AddSingleton<IProviderRegistry, ProviderRegistry>();

        return services;
    }
}

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shared.Worker;
using Shared.Infra;

namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class DependencyInjection
    {
        public static IServiceCollection RegisterSharedWorkerServices(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment, string workerName)
        {
            if (configuration is IConfigurationBuilder configurationBuilder)
                configurationBuilder.AddDotEnvFiles(environment.ContentRootPath, environment.EnvironmentName);

            services.Configure<HostOptions>(options => options.BackgroundServiceExceptionBehavior = BackgroundServiceExceptionBehavior.Ignore);

            services.AddSingleton(new WorkerIdentity(workerName));
            services.AddScoped<ISystemContextInitializer, SystemContextInitializer>();

            return services;
        }
    }
}

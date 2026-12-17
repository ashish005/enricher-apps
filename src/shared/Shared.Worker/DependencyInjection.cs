using Shared.Worker;
using Shared.Infra;
using Shared.Infra.EnricherAi;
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
            services.RegisterSharedInfraServices(configuration);
            services.AddOutboxProcessor();

            services.AddHealthChecks().AddCheck<WorkerHealthCheck>("worker");
            return services;
        }
    }
}
using Shared.Worker;
using Shared.Infra;
using Shared.Infra.EnricherAi;
using Shared.Infra.Services;
using Shared.Infra.Handlers;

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
            services.RegisterSharedBalServices(configuration);
            services.AddOutboxProcessor(configuration);

            // Dynamic channel reconfiguration (shared across all apps)
            // Registers ReconfigureConsumerHandler outbox handler + IMessageConsumerReconfigurer singleton
            services.AddDynamicChannelReconfiguration(configuration);

            services.AddHealthChecks().AddCheck<WorkerHealthCheck>("worker");

            services.AddScoped<IWorkerSecurityContextBuilder, WorkerSecurityContextBuilder>();

            services.AddHostedService<BranchSeedWorker>();
            services.AddOutboxHandler<TenantSeedHandler>();

            return services;
        }
    }
}

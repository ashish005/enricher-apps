using Microsoft.Extensions.Configuration;
using Polly;
using Polly.CircuitBreaker;
using Polly.Retry;

namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class DependencyInjection
    {
        public static void RegisterExternalCoreHttpServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMemoryCache();
            services.AddDistributedMemoryCache();

            services.AddHttpContextAccessor();
            services.RegisterBALCoreHttpClients(configuration);  // Generic authenticated HTTP client (reusable by API and Worker)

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
        }
    }
}
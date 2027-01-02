using Microsoft.Extensions.Configuration;
using Shared.Infra.EnricherAi;

namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class DependencyInjection
    {
        public static void RegisterExternalHttpServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IEnricherAiClient>(sp => sp.GetRequiredService<EnricherAiClient>());
            // enricher-ai-extension — named HttpClient + ApiKey auth + retry/timeout pipeline.
            services.RegisterDownstreamApi<EnricherAiClient, EnricherAiOptions>(configuration, EnricherAiOptions.SectionName);
            // Identity API session validation (Cavu.Web) — one service per base URL config section.
            services.RegisterDownstreamApi<IdentityUserHttpService, IdentityApiOptions>(configuration, IdentityApiOptions.SectionName);
            // Vendor / third-party APIs — one service per ExternalApis:<name> config section.
            // BaseUrl (and secrets) come from .env; Timeout/AuthType/DefaultHeaders come from appsettings.json.
            services.RegisterDownstreamApi<PaymentGatewayHttpService, PaymentGatewayOptions>(configuration, PaymentGatewayOptions.SectionName);
            services.RegisterDownstreamApi<ExchangeRateHttpService, ExchangeRateOptions>(configuration, ExchangeRateOptions.SectionName);
            services.RegisterDownstreamApi<CurrencyConversionHttpService, CurrencyConversionOptions>(configuration, CurrencyConversionOptions.SectionName);
            services.RegisterDownstreamApi<SlackHttpService, SlackOptions>(configuration, SlackOptions.SectionName);
        }
    }
}
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class DependencyInjection
    {
        public static void RegisterExternalHttpServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IEnricherAiClient, EnricherAiClient>();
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
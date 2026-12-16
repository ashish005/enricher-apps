using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Shared.App;
using Shared.Infra;
using Shared.Infra.EnricherAi;

namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class DependencyInjection
    {
        public static void RegisterSharedInfraServices(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
        {
            services.AddScoped<ITimeZoneService, TimeZoneService>();
            services.AddScoped<IOutboxMessageWriter, OutboxMessageWriter>();
            services.AddScoped<IEnricherAiClient, EnricherAiClient>();
        }
    }
}

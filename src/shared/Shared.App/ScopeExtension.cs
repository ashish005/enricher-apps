using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Shared.App;
using Shared.BAL;
using Shared.Infra;
using Shared.Infra.EnricherAi;
using Shared.App.Identity;
using Shared.App.Tenancy;

namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class DependencyInjection
    {
        public static void RegisterAppServices(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment environment)
        {
            if (configuration is IConfigurationBuilder configurationBuilder)
                configurationBuilder.AddDotEnvFiles(environment.ContentRootPath, environment.EnvironmentName);

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            services.AddHealthChecks();
            services.AddControllers();

            services.AddCors(o => o.AddDefaultPolicy(p =>
                p.SetIsOriginAllowed(_ => true)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()));

            services.AddMemoryCache();
            services.AddProblemDetails();
            services.AddHttpContextAccessor();

            services.AddLogging(logging =>
            {
                // Per-request auth noise: anonymous challenges and bearer "challenged"
                // messages are Information-level and drown out real signal. Warnings
                // (token validation failures, etc.) still surface.
                logging.AddFilter("Microsoft.AspNetCore.Authorization", LogLevel.Warning);
                logging.AddFilter("Microsoft.AspNetCore.Authentication", LogLevel.Warning);
            });

            services
                .AddOptions<IdentityAuthenticationOptions>()
                .BindConfiguration(IdentityAuthenticationOptions.SectionName)
                .Validate(o => !string.IsNullOrWhiteSpace(o.Authority), $"{IdentityAuthenticationOptions.SectionName}:Authority is required.")
                .Validate(o => !string.IsNullOrWhiteSpace(o.Audience), $"{IdentityAuthenticationOptions.SectionName}:Audience is required.")
                .ValidateOnStart();

            var authority = configuration[$"{IdentityAuthenticationOptions.SectionName}:Authority"];
            var audience = configuration[$"{IdentityAuthenticationOptions.SectionName}:Audience"];

            services
                .AddAuthentication(options => options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.Authority = authority;
                    options.Audience = audience;
                    options.RequireHttpsMetadata = !environment.IsDevelopment();
                    options.MapInboundClaims = false;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        ValidateLifetime = true,
                        ValidateIssuer = true,
                        ValidIssuer = authority,
                        ClockSkew = TimeSpan.FromMinutes(1)
                    };
                });

            services.AddAuthorization(options =>
            {
                options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
            });

            services.AddScoped<IAuthenticationAdapter, AuthenticationAdapter>();
            services.AddScoped<IIdentitySessionService, IdentitySessionService>();
            services.AddScoped<ITenantContext, TenantContext>();
            services.AddScoped<ITenantEntityMappingService, TenantEntityMappingService>();
            services.AddScoped<ITimeZoneService, TimeZoneService>();
            services.AddScoped<IEnricherAiClient, EnricherAiClient>();
        }
    }
}

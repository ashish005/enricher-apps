using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.App.Identity;
using Shared.App;

namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class DependencyInjection
    {
        public static void RegisterAppServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            services.AddHealthChecks();
            services.AddControllers();
            services.AddCors();
            services.AddMemoryCache();
            services.AddProblemDetails();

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
                    options.RequireHttpsMetadata = builder.Environment.IsProduction();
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
        }
    }
}

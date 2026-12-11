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
            services.AddScoped<IAuthenticationAdapter, AuthenticationAdapter>();

            services.AddScoped<IIdentitySessionService, IdentitySessionService>();
        }
    }
}

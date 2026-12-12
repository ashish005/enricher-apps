using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infra.Persistence;

namespace Microsoft.Extensions.DependencyInjection
{
    public static partial class DependencyInjection
    {
        public static IServiceCollection RegisterHmsInfraDbContext(this IServiceCollection services, IConfiguration configuration)
            => services.RegistereInfra_DbContext(configuration);
    }
}

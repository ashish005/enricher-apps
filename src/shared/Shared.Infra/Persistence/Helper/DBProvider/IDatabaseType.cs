using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace DBProvider
{
    public interface IDatabaseType
    {
        IServiceCollection EnableDatabase(IServiceCollection services, ConnectionSettings connectionOptions);
        DbContextOptionsBuilder GetContextBuilder(DbContextOptionsBuilder optionsBuilder, ConnectionSettings connectionOptions, string connectionString, string migrationAssembly, string dbSchema);
        DbConnectionStringBuilder GetConnectionBuilder(string connectionString);
        DbContextOptionsBuilder<TContext> SetConnectionString<TContext>(DbContextOptionsBuilder<TContext> contextOptionsBuilder, string connectionString) where TContext : DbContext;
    }
}

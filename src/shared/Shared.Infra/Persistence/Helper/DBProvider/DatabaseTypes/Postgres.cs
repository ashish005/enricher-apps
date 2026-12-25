using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
namespace DBProvider
{
    public class Postgres : IDatabaseType
    {
        public IServiceCollection EnableDatabase(IServiceCollection services, ConnectionSettings connectionOptions) => services;

        public DbConnectionStringBuilder GetConnectionBuilder(string connectionString) => new Npgsql.NpgsqlConnectionStringBuilder(connectionString);

        public DbContextOptionsBuilder GetContextBuilder(DbContextOptionsBuilder optionsBuilder, ConnectionSettings connectionOptions, string connectionString, string migrationAssembly, string dbSchema)
            => optionsBuilder.UseNpgsql(connectionString, b => { });

        public DbContextOptionsBuilder<TContext> SetConnectionString<TContext>(DbContextOptionsBuilder<TContext> optionsBuilder, string connectionString) where TContext : DbContext
            => optionsBuilder.UseNpgsql(connectionString);
    }
}

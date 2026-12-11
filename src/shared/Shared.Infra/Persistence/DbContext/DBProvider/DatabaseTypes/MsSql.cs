// using System.Data.Common;
// using Microsoft.Data.SqlClient;
// using Microsoft.EntityFrameworkCore;
// using Microsoft.Extensions.DependencyInjection;
// using Microsoft.Extensions.Options;

// namespace DBProvider
// {
//     public class MsSql : IDatabaseType
//     {
//         public IServiceCollection EnableDatabase(IServiceCollection services, ConnectionSettings connectionOptions) => services;

//         public DbConnectionStringBuilder GetConnectionBuilder(string connectionString) => new SqlConnectionStringBuilder(connectionString);

//         public DbContextOptionsBuilder GetContextBuilder(DbContextOptionsBuilder optionsBuilder, ConnectionSettings connectionOptions, string connectionString, string migrationAssembly, string dbSchema)
//             => optionsBuilder.UseSqlServer(connectionString, builder => builder.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery));

//         public DbContextOptionsBuilder<TContext> SetConnectionString<TContext>(DbContextOptionsBuilder<TContext> contextOptionsBuilder, string connectionString) where TContext : DbContext
//             => contextOptionsBuilder.UseSqlServer(connectionString);
//     }
// }

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessSquare.BuildingBlocks.Infrastructure.Persistence;

/// <summary>Connects a module context to PostgreSQL with its own schema and migration history.</summary>
public static class ModuleDbContextRegistration
{
    public static IServiceCollection AddModuleDbContext<TContext>(this IServiceCollection services, string schema)
        where TContext : DbContext =>
        services.AddDbContext<TContext>((provider, options) =>
        {
            var connection = provider.GetRequiredService<IConfiguration>().GetConnectionString("Default")
                ?? throw new InvalidOperationException("ConnectionStrings:Default is not configured.");
            options.UseModuleNpgsql<TContext>(connection, schema)
                .AddInterceptors(provider.GetRequiredService<AuditInterceptor>());
        });

    public static DbContextOptionsBuilder UseModuleNpgsql<TContext>(this DbContextOptionsBuilder options, string connection, string schema)
        where TContext : DbContext =>
        options.UseNpgsql(connection, npgsql => npgsql
            .MigrationsHistoryTable("__EFMigrationsHistory", schema)
            .MigrationsAssembly(typeof(TContext).Assembly.FullName));
}

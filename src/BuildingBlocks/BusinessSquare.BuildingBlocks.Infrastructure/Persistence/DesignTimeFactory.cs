using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace BusinessSquare.BuildingBlocks.Infrastructure.Persistence;

/// <summary>Lets "dotnet ef" build a module context without starting the host. Never used at runtime.</summary>
public abstract class DesignTimeFactory<TContext>(string schema) : IDesignTimeDbContextFactory<TContext>
    where TContext : DbContext
{
    public TContext CreateDbContext(string[] args)
    {
        var connection = Environment.GetEnvironmentVariable("ConnectionStrings__Default") ?? "Host=localhost;Database=design";
        var options = new DbContextOptionsBuilder<TContext>();
        options.UseModuleNpgsql<TContext>(connection, schema);
        return Create(options.Options);
    }

    protected abstract TContext Create(DbContextOptions<TContext> options);
}

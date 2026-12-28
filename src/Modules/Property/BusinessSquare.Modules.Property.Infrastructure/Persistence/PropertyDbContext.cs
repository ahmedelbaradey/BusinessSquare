using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Properties.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Properties.Infrastructure.Persistence;

public sealed class PropertyDbContext(DbContextOptions<PropertyDbContext> options, IAccessScope scope) : ModuleDbContext(options, scope)
{
    public const string Schema = "property";
    protected override string SchemaName => Schema;

    public DbSet<Property> Properties => Set<Property>();
    public DbSet<Building> Buildings => Set<Building>();
    public DbSet<Floor> Floors => Set<Floor>();

    protected override void ConfigureScope(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Property>().HasQueryFilter(ScopeFilter, x => SeesEverything || VisibleOrganizationIds.Contains(x.OperatorOrganizationId));
        modelBuilder.Entity<Building>().HasQueryFilter(ScopeFilter, x => SeesEverything || VisibleOrganizationIds.Contains(x.Property.OperatorOrganizationId));
        modelBuilder.Entity<Floor>().HasQueryFilter(ScopeFilter, x => SeesEverything || VisibleOrganizationIds.Contains(x.Building.Property.OperatorOrganizationId));
    }
}

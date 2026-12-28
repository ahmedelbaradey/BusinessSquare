using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Persistence;

public sealed class InventoryDbContext(DbContextOptions<InventoryDbContext> options, IAccessScope scope) : ModuleDbContext(options, scope)
{
    public const string Schema = "inventory";
    protected override string SchemaName => Schema;

    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<UnitMedia> UnitMedia => Set<UnitMedia>();

    protected override void ConfigureScope(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Unit>().HasQueryFilter(ScopeFilter, x => SeesEverything || VisibleOrganizationIds.Contains(x.OperatorOrganizationId));
        modelBuilder.Entity<UnitMedia>().HasQueryFilter(ScopeFilter, x => SeesEverything || VisibleOrganizationIds.Contains(x.Unit.OperatorOrganizationId));
    }
}

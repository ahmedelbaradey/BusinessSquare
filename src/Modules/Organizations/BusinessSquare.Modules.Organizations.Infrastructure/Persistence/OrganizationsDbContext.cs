using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Organizations.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Organizations.Infrastructure.Persistence;

public sealed class OrganizationsDbContext(DbContextOptions<OrganizationsDbContext> options, IAccessScope scope) : ModuleDbContext(options, scope)
{
    public const string Schema = "organizations";
    protected override string SchemaName => Schema;

    public DbSet<Organization> Organizations => Set<Organization>();

    protected override void ConfigureScope(ModelBuilder modelBuilder) =>
        modelBuilder.Entity<Organization>().HasQueryFilter(ScopeFilter, x => SeesEverything || VisibleOrganizationIds.Contains(x.Id));
}

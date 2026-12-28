using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Ownership.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Persistence;

public sealed class OwnershipDbContext(DbContextOptions<OwnershipDbContext> options, IAccessScope scope) : ModuleDbContext(options, scope)
{
    public const string Schema = "ownership";

    /// <summary>
    /// Separate from the shared scope filter so it can be lifted alone: a branch may see who owns its property
    /// even when that owner is registered with the parent company.
    /// </summary>
    public const string OwnerScopeFilter = "OwnerAccessScope";
    protected override string SchemaName => Schema;

    public DbSet<Owner> Owners => Set<Owner>();
    public DbSet<PropertyOwnership> Ownerships => Set<PropertyOwnership>();
    public DbSet<OwnershipAgreement> Agreements => Set<OwnershipAgreement>();

    protected override void ConfigureScope(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Owner>().HasQueryFilter(OwnerScopeFilter, x => SeesEverything || VisibleOrganizationIds.Contains(x.RegisteredByOrganizationId));
        modelBuilder.Entity<PropertyOwnership>().HasQueryFilter(ScopeFilter, x => SeesEverything || VisibleOrganizationIds.Contains(x.OperatorOrganizationId));
        modelBuilder.Entity<OwnershipAgreement>().HasQueryFilter(ScopeFilter, x => SeesEverything || VisibleOrganizationIds.Contains(x.OperatorOrganizationId));
    }
}

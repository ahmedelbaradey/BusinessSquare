using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Tenancy.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Tenancy.Infrastructure.Persistence;

public sealed class TenancyDbContext(DbContextOptions<TenancyDbContext> options, IAccessScope scope) : ModuleDbContext(options, scope)
{
    public const string Schema = "tenancy";
    protected override string SchemaName => Schema;

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<TenantMembership> Memberships => Set<TenantMembership>();

    /// <summary>Visible to the staff of the servicing organization and to the tenant's own members.</summary>
    protected override void ConfigureScope(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tenant>().HasQueryFilter(ScopeFilter, x =>
            SeesEverything || VisibleOrganizationIds.Contains(x.ServicingOrganizationId) || VisibleTenantIds.Contains(x.Id));
        modelBuilder.Entity<TenantMembership>().HasQueryFilter(ScopeFilter, x =>
            SeesEverything || VisibleTenantIds.Contains(x.TenantId)
            || Tenants.Any(t => t.Id == x.TenantId && VisibleOrganizationIds.Contains(t.ServicingOrganizationId)));
    }
}

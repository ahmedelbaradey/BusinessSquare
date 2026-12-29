using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Leasing.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Persistence;

public sealed class LeasingDbContext(DbContextOptions<LeasingDbContext> options, IAccessScope scope) : ModuleDbContext(options, scope)
{
    public const string Schema = "leasing";
    protected override string SchemaName => Schema;

    public DbSet<Lead> Leads => Set<Lead>();
    public DbSet<LeadDelivery> Deliveries => Set<LeadDelivery>();
    public DbSet<Viewing> Viewings => Set<Viewing>();

    // A delivery is only ever read together with its lead, or by the background job.
    protected override void ConfigureScope(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Lead>().HasQueryFilter(ScopeFilter, x => SeesEverything || VisibleOrganizationIds.Contains(x.OrganizationId));
        modelBuilder.Entity<Viewing>().HasQueryFilter(ScopeFilter, x => SeesEverything || VisibleOrganizationIds.Contains(x.OrganizationId));
    }
}

using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.BuildingBlocks.Infrastructure.Persistence;

/// <summary>
/// One per module, one PostgreSQL schema per module. Derived contexts add an <see cref="ScopeFilter"/> to every
/// entity that belongs to an organization or tenant, using the scope members below.
/// </summary>
public abstract class ModuleDbContext(DbContextOptions options, IAccessScope scope) : DbContext(options)
{
    public const string SoftDeleteFilter = "SoftDelete";
    public const string ScopeFilter = "AccessScope";

    protected abstract string SchemaName { get; }

    // Read by the query filters; EF re-evaluates them for every query on the current context instance.
    protected bool SeesEverything => scope.IsUnrestricted;
    protected List<Guid> VisibleOrganizationIds => scope.OrganizationIds;
    protected List<Guid> VisibleTenantIds => scope.TenantIds;

    protected sealed override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(SchemaName);
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        ConfigureScope(modelBuilder);

        modelBuilder.Entity<AuditLogEntry>(b =>
        {
            b.ToTable("AuditLog");
            b.Property(x => x.Id).ValueGeneratedNever();
            b.Property(x => x.EntityName).HasMaxLength(100);
            b.Property(x => x.Action).HasMaxLength(20);
            b.Property(x => x.Changes).HasColumnType("jsonb");
            b.HasIndex(x => new { x.EntityName, x.EntityId, x.OccurredAt });
        });
    }

    protected abstract void ConfigureScope(ModelBuilder modelBuilder);
}

using System.Text.Json;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace BusinessSquare.BuildingBlocks.Infrastructure.Persistence;

/// <summary>Stamps audit columns, turns deletes into soft deletes and records the change log.</summary>
public sealed class AuditInterceptor(ICurrentUserService currentUser, TimeProvider clock) : SaveChangesInterceptor
{
    private static readonly HashSet<string> Untracked =
    [
        nameof(AuditedEntity.CreatedAt), nameof(AuditedEntity.CreatedBy), nameof(AuditedEntity.UpdatedAt),
        nameof(AuditedEntity.UpdatedBy), nameof(AuditedEntity.DeletedAt), nameof(AuditedEntity.DeletedBy),
        nameof(AuditedEntity.IsDeleted), nameof(AuditedEntity.Version), nameof(AuditedEntity.Id)
    ];

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken ct = default)
    {
        if (eventData.Context is { } db) Apply(db);
        return base.SavingChangesAsync(eventData, result, ct);
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result) =>
        throw new NotSupportedException("Use SaveChangesAsync.");

    private void Apply(DbContext db)
    {
        var now = clock.GetUtcNow();
        var userId = currentUser.UserId;
        var logsChanges = db is ModuleDbContext;

        foreach (var entry in db.ChangeTracker.Entries<IAuditable>().ToList())
        {
            var action = entry.State switch
            {
                EntityState.Added => "Created",
                EntityState.Modified => "Updated",
                EntityState.Deleted => "Deleted",
                _ => null
            };
            if (action is null) continue;

            var changes = logsChanges ? Describe(entry) : null;

            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.CreatedBy ??= userId;
            }
            else
            {
                if (entry.State == EntityState.Deleted && entry.Entity is ISoftDeletable deleted)
                {
                    entry.State = EntityState.Modified;
                    deleted.IsDeleted = true;
                    deleted.DeletedAt = now;
                    deleted.DeletedBy = userId;
                }
                entry.Entity.UpdatedAt = now;
                entry.Entity.UpdatedBy = userId;
            }

            if (changes is not null && entry.Entity is Entity entity)
                db.Add(new AuditLogEntry
                {
                    EntityName = entry.Metadata.ClrType.Name,
                    EntityId = entity.Id,
                    Action = action,
                    Changes = JsonSerializer.Serialize(changes),
                    UserId = userId,
                    OccurredAt = now
                });
        }
    }

    private static Dictionary<string, object> Describe(EntityEntry entry)
    {
        var changes = new Dictionary<string, object>();
        foreach (var property in entry.Properties)
        {
            if (Untracked.Contains(property.Metadata.Name)) continue;
            var before = entry.State == EntityState.Added ? null : property.OriginalValue;
            var after = entry.State == EntityState.Deleted ? null : property.CurrentValue;
            if (!Equals(before, after))
                changes[property.Metadata.Name] = new { old = before?.ToString(), @new = after?.ToString() };
        }
        return changes;
    }
}

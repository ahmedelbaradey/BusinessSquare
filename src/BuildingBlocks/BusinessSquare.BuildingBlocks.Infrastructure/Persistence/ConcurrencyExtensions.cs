using BusinessSquare.BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.BuildingBlocks.Infrastructure.Persistence;

/// <summary>Protects records and totals from simultaneous writers.</summary>
public static class ConcurrencyExtensions
{
    /// <summary>Makes the update fail with a conflict if the record changed since the caller read it.</summary>
    public static void ExpectVersion(this DbContext db, AuditedEntity entity, uint version) =>
        db.Entry(entity).Property(x => x.Version).OriginalValue = version;

    /// <summary>Serializes writers that must agree on an aggregate-wide total, until the current transaction ends.</summary>
    public static Task LockAsync(this DbContext db, Guid resource, CancellationToken ct) =>
        db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(hashtextextended({resource.ToString()}, 0))", ct);
}

using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.BuildingBlocks.Infrastructure.Persistence;

/// <summary>Protects records and totals from simultaneous writers.</summary>
public static class ConcurrencyExtensions
{
    /// <summary>
    /// Refuses a change that was based on an older copy of the record. Checked first, so the user is told to reload instead of being told
    /// that a change makes no sense. A change made after this check is still caught when saving, by the row version.
    /// </summary>
    public static void ExpectVersion(this DbContext db, AuditedEntity entity, uint version)
    {
        if (db.Entry(entity).Property(x => x.Version).OriginalValue != version) throw new ConflictException(CommonErrorCodes.ConcurrencyConflict);
    }

    /// <summary>Serializes writers that must agree on an aggregate-wide total, until the current transaction ends.</summary>
    public static Task LockAsync(this DbContext db, Guid resource, CancellationToken ct) =>
        db.Database.ExecuteSqlAsync($"SELECT pg_advisory_xact_lock(hashtextextended({resource.ToString()}, 0))", ct);
}

using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Modules.Ownership.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Services;

internal sealed class AgreementDirectory(OwnershipDbContext db) : IAgreementDirectory
{
    public Task<bool> AnyCoversAsync(Guid placeId, CancellationToken ct) =>
        db.Agreements.IgnoreQueryFilters([ModuleDbContext.ScopeFilter]).AnyAsync(x => x.PlaceId == placeId && x.Status != AgreementStatus.Terminated, ct);

    public async Task<IReadOnlyDictionary<Guid, bool>> GetFillByPlaceAsync(DateOnly day, CancellationToken ct) =>
        await db.Agreements.Where(x => x.Status == AgreementStatus.Active && x.StartDate <= day && (x.EndDate == null || x.EndDate >= day))
            .GroupBy(x => x.PlaceId).Select(x => new { x.Key, IsFill = x.Any(a => a.Type == AgreementType.Fill) }).ToDictionaryAsync(x => x.Key, x => x.IsFill, ct);
}

using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Dtos;
using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Modules.Ownership.Infrastructure.Services;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Persistence.Readers;

internal sealed class PropertyOwnershipReader(OwnershipDbContext db, OwnedPropertyLookup properties) : IPropertyOwnershipReader
{
    public async Task<IReadOnlyList<PropertyOwnershipDto>> ListAsync(Guid propertyId, CancellationToken ct)
    {
        await properties.FindAsync(propertyId, ct);
        return await db.Ownerships.AsNoTracking().IgnoreQueryFilters([OwnershipDbContext.OwnerScopeFilter])
            .Where(x => x.PropertyId == propertyId).OrderByDescending(x => x.EffectiveFrom).ThenByDescending(x => x.SharePercentage)
            .Select(x => new PropertyOwnershipDto(x.Id, x.OwnerId, new LocalizedName(x.Owner.NameAr, x.Owner.NameEn), x.SharePercentage, x.EffectiveFrom, x.EffectiveTo, x.Version))
            .ToListAsync(ct);
    }
}

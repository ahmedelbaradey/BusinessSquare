using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;
using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Modules.Ownership.Infrastructure.Services;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Persistence.Readers;

internal sealed class AgreementReader(OwnershipDbContext db, OwnedPropertyLookup properties) : IAgreementReader
{
    public async Task<IReadOnlyList<OwnershipAgreementDto>> ListAsync(Guid propertyId, CancellationToken ct)
    {
        await properties.FindAsync(propertyId, ct);
        return await db.Agreements.AsNoTracking().IgnoreQueryFilters([OwnershipDbContext.OwnerScopeFilter])
            .Where(x => x.PropertyId == propertyId).OrderByDescending(x => x.StartDate)
            .Select(x => new OwnershipAgreementDto(x.Id, x.OwnerId, new LocalizedName(x.Owner.NameAr, x.Owner.NameEn), x.Type, x.ReferenceNumber, x.StartDate, x.EndDate, x.Status, x.Version))
            .ToListAsync(ct);
    }
}

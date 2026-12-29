using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Properties.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Properties.Infrastructure.Services;

internal sealed class PublicPropertyDirectory(PropertyDbContext db) : IPublicPropertyDirectory
{
    public async Task<IReadOnlyDictionary<Guid, PublicProperty>> GetActiveAsync(CancellationToken ct) =>
        await db.Properties.IgnoreQueryFilters([ModuleDbContext.ScopeFilter]).Where(x => x.IsActive)
            .Select(x => new PublicProperty(x.Id, new LocalizedName(x.NameAr, x.NameEn), x.Governorate, x.City, new LocalizedName(x.AddressAr, x.AddressEn), x.Latitude, x.Longitude))
            .ToDictionaryAsync(x => x.Id, ct);

    public Task<FloorLabel?> FindFloorLabelAsync(Guid floorId, CancellationToken ct) =>
        db.Floors.IgnoreQueryFilters([ModuleDbContext.ScopeFilter]).Where(x => x.Id == floorId)
            .Select(x => new FloorLabel(x.Number, new LocalizedName(x.Building.NameAr, x.Building.NameEn), new LocalizedName(x.Building.Property.NameAr, x.Building.Property.NameEn)))
            .SingleOrDefaultAsync(ct);
}

using BusinessSquare.Modules.Properties.Domain;
using BusinessSquare.Modules.Properties.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Properties.Infrastructure.Services;

internal sealed class PropertyDirectory(PropertyDbContext db) : IPropertyDirectory
{
    public Task<PropertySummary?> FindPropertyAsync(Guid propertyId, CancellationToken ct) =>
        db.Properties.Where(x => x.Id == propertyId)
            .Select(x => new PropertySummary(x.Id, x.OperatorOrganizationId)).SingleOrDefaultAsync(ct);

    public Task<FloorLocation?> FindFloorAsync(Guid floorId, CancellationToken ct) =>
        db.Floors.Where(x => x.Id == floorId)
            .Select(x => new FloorLocation(x.Id, x.BuildingId, x.Building.PropertyId, x.Building.Property.OperatorOrganizationId)).SingleOrDefaultAsync(ct);

    public async Task<IReadOnlyDictionary<Guid, FloorLabel>> GetFloorLabelsAsync(IReadOnlyCollection<Guid> floorIds, CancellationToken ct) =>
        await db.Floors.Where(x => floorIds.Contains(x.Id))
            .Select(x => new
            {
                x.Id,
                Label = new FloorLabel(x.Number, new LocalizedName(x.Building.NameAr, x.Building.NameEn),
                    new LocalizedName(x.Building.Property.NameAr, x.Building.Property.NameEn))
            })
            .ToDictionaryAsync(x => x.Id, x => x.Label, ct);

    public async Task<IReadOnlyList<BuildingPlace>> GetBuildingsAsync(IReadOnlyCollection<Guid> propertyIds, CancellationToken ct) =>
        await db.Buildings.Where(x => propertyIds.Contains(x.PropertyId)).OrderBy(x => x.Code)
            .Select(x => new BuildingPlace(x.Id, x.PropertyId, new LocalizedName(x.NameAr, x.NameEn),
                x.Floors.OrderBy(f => f.Number).Select(f => new FloorPlace(f.Id, f.Number)).ToList()))
            .ToListAsync(ct);

    public async Task<IReadOnlyDictionary<Guid, LocalizedName>> GetNamesAsync(IReadOnlyCollection<Guid> propertyIds, CancellationToken ct) =>
        await db.Properties.Where(x => propertyIds.Contains(x.Id)).ToDictionaryAsync(x => x.Id, x => new LocalizedName(x.NameAr, x.NameEn), ct);

    public async Task<PropertyCounts> CountAsync(CancellationToken ct) =>
        new(await db.Properties.CountAsync(ct), await db.Buildings.CountAsync(ct));
}

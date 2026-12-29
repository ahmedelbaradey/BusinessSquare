using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Dtos;
using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Services;

/// <summary>Puts together what the Property and Inventory modules know about the parts of a property.</summary>
internal sealed class AgreementPlaces(OwnedPropertyLookup lookup, IPropertyDirectory properties, IUnitDirectory units) : IAgreementPlaceReader
{
    public async Task<IReadOnlyList<AgreementPlaceDto>> ListAsync(Guid propertyId, CancellationToken ct)
    {
        await lookup.FindAsync(propertyId, ct);
        return await FindAsync([propertyId], ct);
    }

    /// <summary>From large to small: each building is followed by its floors, and each floor by its units.</summary>
    public async Task<IReadOnlyList<AgreementPlaceDto>> FindAsync(IReadOnlyCollection<Guid> propertyIds, CancellationToken ct)
    {
        if (propertyIds.Count == 0) return [];
        var buildings = await properties.GetBuildingsAsync(propertyIds, ct);
        var unitsOnFloor = (await units.GetPlacesAsync(propertyIds, ct)).ToLookup(x => x.FloorId);
        return
        [
            .. buildings.SelectMany(building => building.Floors
                .SelectMany(floor => unitsOnFloor[floor.Id]
                    .Select(unit => new AgreementPlaceDto(unit.Id, AgreementCoverage.Unit, building.Name, floor.Number, unit.Code))
                    .Prepend(new AgreementPlaceDto(floor.Id, AgreementCoverage.Floor, building.Name, floor.Number, null)))
                .Prepend(new AgreementPlaceDto(building.Id, AgreementCoverage.Building, building.Name, null, null)))
        ];
    }
}

using BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.AddBuilding;
using BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.UpdateBuilding;

namespace BusinessSquare.Modules.Properties.Application.Abstractions;

public interface IBuildingWriter
{
    Task<Guid> AddAsync(AddBuildingCommand command, CancellationToken ct);
    Task UpdateAsync(UpdateBuildingCommand command, CancellationToken ct);
    Task DeleteAsync(Guid propertyId, Guid buildingId, CancellationToken ct);
}

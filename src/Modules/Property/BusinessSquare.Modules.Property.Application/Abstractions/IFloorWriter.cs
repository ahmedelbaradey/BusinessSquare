using BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.AddFloor;
using BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.UpdateFloor;

namespace BusinessSquare.Modules.Properties.Application.Abstractions;

public interface IFloorWriter
{
    Task<Guid> AddAsync(AddFloorCommand command, CancellationToken ct);
    Task UpdateAsync(UpdateFloorCommand command, CancellationToken ct);
    Task DeleteAsync(Guid propertyId, Guid floorId, CancellationToken ct);
}

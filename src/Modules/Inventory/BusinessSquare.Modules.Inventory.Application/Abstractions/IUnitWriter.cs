using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.CreateUnit;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.UpdateUnit;

namespace BusinessSquare.Modules.Inventory.Application.Abstractions;

public interface IUnitWriter
{
    Task<Guid> CreateAsync(CreateUnitCommand command, CancellationToken ct);
    Task UpdateAsync(UpdateUnitCommand command, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}

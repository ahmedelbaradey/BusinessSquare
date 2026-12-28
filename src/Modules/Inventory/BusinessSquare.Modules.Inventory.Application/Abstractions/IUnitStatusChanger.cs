using BusinessSquare.Modules.Inventory.Domain;

namespace BusinessSquare.Modules.Inventory.Application.Abstractions;

public interface IUnitStatusChanger
{
    /// <summary>Applies one status change to the unit, provided it has not been edited since <paramref name="version"/>.</summary>
    Task ApplyAsync(Guid id, uint version, Action<Unit> change, CancellationToken ct);
}

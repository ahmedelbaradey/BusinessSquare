namespace BusinessSquare.Modules.Inventory.Application.Abstractions;

public interface IUnitMediaReader
{
    Task<MediaContent> OpenAsync(Guid unitId, Guid mediaId, CancellationToken ct);
}

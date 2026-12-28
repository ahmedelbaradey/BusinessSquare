using BusinessSquare.Modules.Inventory.Application.Features.Media.Commands.UploadUnitMedia;

namespace BusinessSquare.Modules.Inventory.Application.Abstractions;

public interface IUnitMediaWriter
{
    Task<Guid> AddAsync(UploadUnitMediaCommand command, string contentType, CancellationToken ct);
    Task DeleteAsync(Guid unitId, Guid mediaId, CancellationToken ct);
}

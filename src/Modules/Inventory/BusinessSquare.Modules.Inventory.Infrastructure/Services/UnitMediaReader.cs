using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Infrastructure.Persistence.Repositories;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Services;

internal sealed class UnitMediaReader(UnitMediaRepository repository, IFileStorage storage) : IUnitMediaReader
{
    public async Task<MediaContent> OpenAsync(Guid unitId, Guid mediaId, CancellationToken ct)
    {
        var media = await repository.FindAsync(unitId, mediaId, ct) ?? throw new NotFoundException("unit.file_not_found");
        var content = await storage.OpenReadAsync(media.StorageKey, ct) ?? throw new NotFoundException("unit.file_not_found");
        return new MediaContent(content, media.ContentType, media.FileName);
    }
}

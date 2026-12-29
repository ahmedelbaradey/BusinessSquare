using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Application.Features.Media.Commands.UploadUnitMedia;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Modules.Inventory.Infrastructure.Persistence.Repositories;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Services;

internal sealed class UnitMediaWriter(UnitRepository units, UnitMediaRepository repository, IFileStorage storage) : IUnitMediaWriter
{
    public async Task<Guid> AddAsync(UploadUnitMediaCommand command, string contentType, CancellationToken ct)
    {
        var unit = await FindUnitAsync(command.UnitId, ct);
        var key = $"units/{unit.Id:N}/{Guid.NewGuid():N}";
        var media = unit.AddMedia(command.Kind, key, Path.GetFileName(command.FileName), contentType, command.Content.Length);
        await storage.SaveAsync(key, command.Content, ct);
        repository.Add(media);
        return media.Id;
    }

    public async Task DeleteAsync(Guid unitId, Guid mediaId, CancellationToken ct) =>
        repository.Remove((await FindUnitAsync(unitId, ct)).ReleaseMedia(mediaId));

    private async Task<Unit> FindUnitAsync(Guid id, CancellationToken ct) =>
        await units.FindWithMediaAsync(id, ct) ?? throw new NotFoundException(UnitErrorCodes.NotFound);
}

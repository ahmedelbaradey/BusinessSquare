using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;

namespace BusinessSquare.Modules.Inventory.Application.Features.Media.Queries.DownloadUnitMedia;

internal sealed class DownloadUnitMediaQueryHandler(IUnitMediaReader media) : IQueryHandler<DownloadUnitMediaQuery, MediaContent>
{
    public Task<MediaContent> Handle(DownloadUnitMediaQuery request, CancellationToken ct) => media.OpenAsync(request.UnitId, request.MediaId, ct);
}

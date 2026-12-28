using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;

namespace BusinessSquare.Modules.Inventory.Application.Features.Media.Queries.DownloadUnitMedia;

internal sealed class DownloadUnitMediaQueryHandler(IUnitMediaReader media) : IQueryHandler<DownloadUnitMediaQuery, BaseResponse<MediaContent>>
{
    public async Task<BaseResponse<MediaContent>> Handle(DownloadUnitMediaQuery request, CancellationToken ct) =>
        Response.Success(await media.OpenAsync(request.UnitId, request.MediaId, ct));
}

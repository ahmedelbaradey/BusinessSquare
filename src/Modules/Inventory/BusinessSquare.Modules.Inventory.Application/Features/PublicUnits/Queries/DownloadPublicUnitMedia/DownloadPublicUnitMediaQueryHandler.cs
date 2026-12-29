using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;

namespace BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.DownloadPublicUnitMedia;

internal sealed class DownloadPublicUnitMediaQueryHandler(IPublicUnitReader units) : IQueryHandler<DownloadPublicUnitMediaQuery, BaseResponse<MediaContent>>
{
    public async Task<BaseResponse<MediaContent>> Handle(DownloadPublicUnitMediaQuery request, CancellationToken ct) =>
        Response.Success(await units.OpenMediaAsync(request.UnitId, request.MediaId, ct));
}

using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;

namespace BusinessSquare.Modules.Inventory.Application.Features.Media.Queries.DownloadUnitMedia;

public sealed record DownloadUnitMediaQuery(Guid UnitId, Guid MediaId) : IQuery<BaseResponse<MediaContent>>;

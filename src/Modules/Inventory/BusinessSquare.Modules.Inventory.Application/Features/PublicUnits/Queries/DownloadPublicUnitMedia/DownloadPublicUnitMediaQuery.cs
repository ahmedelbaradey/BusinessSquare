using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Abstractions;

namespace BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.DownloadPublicUnitMedia;

public sealed record DownloadPublicUnitMediaQuery(Guid UnitId, Guid MediaId) : IQuery<BaseResponse<MediaContent>>;

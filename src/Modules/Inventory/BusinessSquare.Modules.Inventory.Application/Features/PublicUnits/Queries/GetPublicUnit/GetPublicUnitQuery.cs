using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Dtos;

namespace BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.GetPublicUnit;

public sealed record GetPublicUnitQuery(Guid Id) : IQuery<BaseResponse<PublicUnitDto>>;

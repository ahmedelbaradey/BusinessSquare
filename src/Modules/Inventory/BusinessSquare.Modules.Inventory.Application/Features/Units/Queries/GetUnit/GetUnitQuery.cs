using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Dtos;

namespace BusinessSquare.Modules.Inventory.Application.Features.Units.Queries.GetUnit;

public sealed record GetUnitQuery(Guid Id) : IQuery<BaseResponse<UnitDto>>;

using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Inventory.Application.Abstractions;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Dtos;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.GetPublicUnit;

internal sealed class GetPublicUnitQueryHandler(IPublicUnitReader units, IPublicPropertyDirectory properties) : IQueryHandler<GetPublicUnitQuery, BaseResponse<PublicUnitDto>>
{
    public async Task<BaseResponse<PublicUnitDto>> Handle(GetPublicUnitQuery request, CancellationToken ct)
    {
        var unit = await units.GetAsync(request.Id, ct);
        var property = (await properties.GetActiveAsync(ct)).GetValueOrDefault(unit.PropertyId) ?? throw new NotFoundException(UnitErrorCodes.NoLongerAvailable);
        return Response.Success(unit with { Property = property, Location = await properties.FindFloorLabelAsync(unit.FloorId, ct) });
    }
}

using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Dtos;

namespace BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Queries.ListPropertyOwnerships;

internal sealed class ListPropertyOwnershipsQueryHandler(IPropertyOwnershipReader ownerships)
    : IQueryHandler<ListPropertyOwnershipsQuery, BaseResponse<IReadOnlyList<PropertyOwnershipDto>>>
{
    public async Task<BaseResponse<IReadOnlyList<PropertyOwnershipDto>>> Handle(ListPropertyOwnershipsQuery request, CancellationToken ct) =>
        Response.Success(await ownerships.ListAsync(request.PropertyId, ct));
}

using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Dtos;

namespace BusinessSquare.Modules.Ownership.Application.Features.Owners.Queries.ListOwners;

internal sealed class ListOwnersQueryHandler(IOwnerReader owners) : IQueryHandler<ListOwnersQuery, BaseResponse<PaginatedResult<OwnerDto>>>
{
    public async Task<BaseResponse<PaginatedResult<OwnerDto>>> Handle(ListOwnersQuery request, CancellationToken ct) =>
        Response.Success(await owners.ListAsync(request, ct));
}

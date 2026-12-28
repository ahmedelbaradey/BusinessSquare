using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Ownership.Application.Abstractions;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Dtos;

namespace BusinessSquare.Modules.Ownership.Application.Features.Owners.Queries.GetOwner;

internal sealed class GetOwnerQueryHandler(IOwnerReader owners) : IQueryHandler<GetOwnerQuery, BaseResponse<OwnerDto>>
{
    public async Task<BaseResponse<OwnerDto>> Handle(GetOwnerQuery request, CancellationToken ct) =>
        Response.Success(await owners.GetAsync(request.Id, ct));
}

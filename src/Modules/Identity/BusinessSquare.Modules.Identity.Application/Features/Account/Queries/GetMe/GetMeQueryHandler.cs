using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Common;
using BusinessSquare.Modules.Identity.Application.Features.Account.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Account.Queries.GetMe;

internal sealed class GetMeQueryHandler(IAccountProfileReader profiles, ICurrentUserService currentUser) : IQueryHandler<GetMeQuery, BaseResponse<MeResponse>>
{
    public async Task<BaseResponse<MeResponse>> Handle(GetMeQuery request, CancellationToken ct) =>
        Response.Success(await profiles.GetAsync(currentUser.RequireUserId(), ct));
}

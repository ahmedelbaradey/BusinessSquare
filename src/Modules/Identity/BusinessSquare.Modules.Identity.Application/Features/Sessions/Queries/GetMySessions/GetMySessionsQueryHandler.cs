using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Common;
using BusinessSquare.Modules.Identity.Application.Features.Sessions.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Sessions.Queries.GetMySessions;

internal sealed class GetMySessionsQueryHandler(ISessionReader sessions, ICurrentUserService currentUser)
    : IQueryHandler<GetMySessionsQuery, BaseResponse<IReadOnlyList<SessionDto>>>
{
    public async Task<BaseResponse<IReadOnlyList<SessionDto>>> Handle(GetMySessionsQuery request, CancellationToken ct) =>
        Response.Success(await sessions.ListActiveAsync(currentUser.RequireUserId(), ct));
}

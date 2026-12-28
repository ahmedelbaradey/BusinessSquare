using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Features.Sessions.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Sessions.Queries.GetMySessions;

public sealed record GetMySessionsQuery : IQuery<BaseResponse<IReadOnlyList<SessionDto>>>;

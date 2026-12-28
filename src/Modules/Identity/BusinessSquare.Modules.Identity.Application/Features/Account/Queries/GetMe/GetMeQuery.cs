using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Features.Account.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Account.Queries.GetMe;

public sealed record GetMeQuery : IQuery<BaseResponse<MeResponse>>;

using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Queries.GetUser;

public sealed record GetUserQuery(Guid Id) : IQuery<BaseResponse<UserDetailsDto>>;

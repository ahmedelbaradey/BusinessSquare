using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.RefreshToken;

public sealed record RefreshTokenCommand(string RefreshToken) : ICommand<BaseResponse<AuthTokens>>;

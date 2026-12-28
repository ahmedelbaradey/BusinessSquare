using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.SignIn;

public sealed record SignInCommand(string Email, string Password, ClientInfo Client) : ICommand<BaseResponse<AuthTokens>>;

using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Web;
using BusinessSquare.Modules.Identity.Api.Requests;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.RefreshToken;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.SignIn;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.SignOut;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace BusinessSquare.Modules.Identity.Api.Controllers;

[Route("api/v1/auth")]
public sealed class AuthenticationController : ApiControllerBase
{
    public const string RateLimitPolicy = "auth";

    [AllowAnonymous, EnableRateLimiting(RateLimitPolicy), HttpPost("sign-in")]
    public Task<ActionResult<BaseResponse<AuthTokens>>> SignIn(SignInRequest request) =>
        Send(new SignInCommand(request.Email, request.Password,
            new ClientInfo(HttpContext.Connection.RemoteIpAddress?.ToString(), Request.Headers.UserAgent.ToString())));

    [AllowAnonymous, HttpPost("refresh")]
    public Task<ActionResult<BaseResponse<AuthTokens>>> Refresh(RefreshTokenCommand command) => Send(command);

    [HttpPost("sign-out")]
    public Task<ActionResult<BaseResponse<bool>>> SignOutCurrent() => Send(new SignOutCommand());
}

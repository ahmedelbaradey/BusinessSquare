using System.Net;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.RefreshToken;

internal sealed class RefreshTokenCommandHandler(ITokenRefreshService tokens) : ICommandHandler<RefreshTokenCommand, BaseResponse<AuthTokens>>
{
    // Returned, not thrown, so a session revoked because of token reuse stays revoked.
    public async Task<BaseResponse<AuthTokens>> Handle(RefreshTokenCommand request, CancellationToken ct) =>
        await tokens.RefreshAsync(request.RefreshToken, ct) is { } renewed
            ? Response.Success(renewed)
            : Response.Failure<AuthTokens>(HttpStatusCode.Unauthorized, AuthErrorCodes.InvalidRefreshToken);
}

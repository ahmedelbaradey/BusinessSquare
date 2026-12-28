using System.Net;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.SignIn;

internal sealed class SignInCommandHandler(ISignInService signIn) : ICommandHandler<SignInCommand, BaseResponse<AuthTokens>>
{
    // A failure is returned, not thrown, so the failed-attempt counter is committed.
    public async Task<BaseResponse<AuthTokens>> Handle(SignInCommand request, CancellationToken ct) =>
        await signIn.SignInAsync(request.Email, request.Password, request.Client, ct) is { } tokens
            ? Response.Success(tokens)
            : Response.Failure<AuthTokens>(HttpStatusCode.Unauthorized, AuthErrorCodes.InvalidCredentials);
}

using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.RefreshToken;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.SignIn;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.SignOut;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Dtos;
using BusinessSquare.Modules.Identity.Domain;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class AuthenticationHandlerTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static readonly AuthTokens Tokens = new("access", DateTimeOffset.UnixEpoch, "refresh", DateTimeOffset.UnixEpoch);
    private static readonly SignInCommand SignIn = new("sara@example.com", "secret", new ClientInfo(null, null));

    [Fact]
    public async Task SignInCommandHandler_returns_the_tokens()
    {
        var service = Substitute.For<ISignInService>();
        service.SignInAsync(SignIn.Email, SignIn.Password, SignIn.Client, Ct).Returns(Tokens);
        Assert.Equal(Tokens, (await new SignInCommandHandler(service).Handle(SignIn, Ct)).Data);
    }

    [Fact]
    public async Task SignInCommandHandler_returns_a_failure_instead_of_throwing_so_the_attempt_is_counted()
    {
        var response = await new SignInCommandHandler(Substitute.For<ISignInService>()).Handle(SignIn, Ct);
        Assert.Equal((401, "auth.invalid_credentials"), (response.StatusCode, response.Code));
    }

    [Fact]
    public async Task RefreshTokenCommandHandler_returns_new_tokens_or_a_failure()
    {
        var service = Substitute.For<ITokenRefreshService>();
        service.RefreshAsync("good", Ct).Returns(Tokens);
        var handler = new RefreshTokenCommandHandler(service);
        Assert.Equal(Tokens, (await handler.Handle(new RefreshTokenCommand("good"), Ct)).Data);
        Assert.Equal("auth.invalid_refresh_token", (await handler.Handle(new RefreshTokenCommand("bad"), Ct)).Code);
    }

    [Fact]
    public async Task SignOutCommandHandler_ends_the_current_session()
    {
        var sessions = Substitute.For<ISessionTerminator>();
        Answer.IsDone(await new SignOutCommandHandler(sessions, new SignedInUser()).Handle(new SignOutCommand(), Ct));
        await sessions.Received(1).TerminateAsync(SignedInUser.Session, SessionTerminationReason.UserLogout, Ct);
    }
}

using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Account.Commands.ChangePassword;
using BusinessSquare.Modules.Identity.Application.Features.Account.Dtos;
using BusinessSquare.Modules.Identity.Application.Features.Account.Queries.GetMe;
using BusinessSquare.Modules.Identity.Application.Features.Sessions.Commands.SignOutOtherSessions;
using BusinessSquare.Modules.Identity.Application.Features.Sessions.Dtos;
using BusinessSquare.Modules.Identity.Application.Features.Sessions.Queries.GetMySessions;
using BusinessSquare.Modules.Identity.Domain;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class AccountHandlerTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [Fact]
    public async Task GetMeQueryHandler_returns_the_callers_own_profile()
    {
        var profiles = Substitute.For<IAccountProfileReader>();
        var me = new MeResponse(SignedInUser.User, "Sara", "sara@example.com", "ar", false, [], [], []);
        profiles.GetAsync(SignedInUser.User, Ct).Returns(me);
        Assert.Equal(me, (await new GetMeQueryHandler(profiles, new SignedInUser()).Handle(new GetMeQuery(), Ct)).Data);
    }

    [Fact]
    public async Task GetMeQueryHandler_refuses_a_request_without_a_user() => await Assert.ThrowsAsync<ForbiddenException>(() =>
        new GetMeQueryHandler(Substitute.For<IAccountProfileReader>(), Substitute.For<ICurrentUserService>()).Handle(new GetMeQuery(), Ct));

    [Fact]
    public async Task ChangePasswordCommandHandler_keeps_only_the_current_session()
    {
        var (passwords, sessions) = (Substitute.For<IPasswordService>(), Substitute.For<ISessionTerminator>());
        Answer.IsDone(await new ChangePasswordCommandHandler(passwords, sessions, new SignedInUser()).Handle(new ChangePasswordCommand("old", "new"), Ct));
        await passwords.Received(1).ChangeAsync(SignedInUser.User, "old", "new", Ct);
        await sessions.Received(1).TerminateAllAsync(SignedInUser.User, SessionTerminationReason.PasswordChanged, SignedInUser.Session, Ct);
    }

    [Fact]
    public async Task GetMySessionsQueryHandler_lists_the_callers_own_sessions()
    {
        var reader = Substitute.For<ISessionReader>();
        SessionDto[] sessions = [new(SignedInUser.Session, default, default, default, null, null)];
        reader.ListActiveAsync(SignedInUser.User, Ct).Returns(sessions);
        Assert.Same(sessions, (await new GetMySessionsQueryHandler(reader, new SignedInUser()).Handle(new GetMySessionsQuery(), Ct)).Data);
    }

    [Fact]
    public async Task SignOutOtherSessionsCommandHandler_keeps_only_the_current_session()
    {
        var sessions = Substitute.For<ISessionTerminator>();
        Answer.IsDone(await new SignOutOtherSessionsCommandHandler(sessions, new SignedInUser()).Handle(new SignOutOtherSessionsCommand(), Ct));
        await sessions.Received(1).TerminateAllAsync(SignedInUser.User, SessionTerminationReason.SecurityRevocation, SignedInUser.Session, Ct);
    }
}

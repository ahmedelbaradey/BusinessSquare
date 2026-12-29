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
using BusinessSquare.Shared.Contracts;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class AccountHandlerTests
{
    private static readonly CancellationToken Ct = CancellationToken.None;

    [Fact]
    public async Task GetMeQueryHandler_returns_the_callers_own_profile_with_company_roles_added_to_those_in_its_branches()
    {
        var (profiles, organizations) = (Substitute.For<IAccountProfileReader>(), Substitute.For<IOrganizationDirectory>());
        var (company, branch) = (Guid.NewGuid(), Guid.NewGuid());
        profiles.GetAsync(SignedInUser.User, Ct).Returns(new MeResponse(
            SignedInUser.User, "Sara", "sara@example.com", "ar", false, [], [], [], [new(company, ["Units.View"]), new(branch, ["Units.View", "Units.Edit"])]));
        organizations.ExpandToBranchesAsync(default!, default).ReturnsForAnyArgs(
            new[] { (company, company), (company, branch), (branch, branch) }.ToLookup(x => x.Item1, x => x.Item2));

        var me = (await new GetMeQueryHandler(profiles, organizations, new SignedInUser()).Handle(new GetMeQuery(), Ct)).Data!;
        Assert.Equal("Sara", me.FullName);
        Assert.Equal(2, me.OrganizationPermissions.Count);
        Assert.Equal(["Units.View"], me.OrganizationPermissions.Single(x => x.OrganizationId == company).Permissions);
        Assert.Equal(["Units.View", "Units.Edit"], me.OrganizationPermissions.Single(x => x.OrganizationId == branch).Permissions);
    }

    [Fact]
    public async Task GetMeQueryHandler_refuses_a_request_without_a_user() => await Assert.ThrowsAsync<ForbiddenException>(() =>
        new GetMeQueryHandler(Substitute.For<IAccountProfileReader>(), Substitute.For<IOrganizationDirectory>(), Substitute.For<ICurrentUserService>()).Handle(new GetMeQuery(), Ct));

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

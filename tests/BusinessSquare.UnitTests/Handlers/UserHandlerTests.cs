using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.CreateUser;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserRoles;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserStatus;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.UpdateUser;
using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;
using BusinessSquare.Modules.Identity.Application.Features.Users.Queries.GetUser;
using BusinessSquare.Modules.Identity.Application.Features.Users.Queries.ListUsers;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Shared.Contracts;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class UserHandlerTests
{
    private static readonly Guid Id = Guid.NewGuid(), OtherId = Guid.NewGuid();
    private static readonly CancellationToken Ct = CancellationToken.None;

    private readonly IOrganizationDirectory _organizations = Substitute.For<IOrganizationDirectory>();
    private readonly IUserReader _reader = Substitute.For<IUserReader>();
    private static readonly UserDto User = new(Id, "Sara", "sara@example.com", null, "ar", AccountStatus.Active, [], default);

    [Fact]
    public async Task ListUsersQueryHandler_returns_the_page()
    {
        var (query, page) = (new ListUsersQuery(), Samples.Page(User));
        _reader.ListAsync(query, Ct).Returns(page);
        Assert.Same(page, (await new ListUsersQueryHandler(_reader).Handle(query, Ct)).Data);
    }

    [Fact]
    public async Task GetUserQueryHandler_names_the_organizations()
    {
        _reader.GetAsync(Id, Ct).Returns(new UserDetailsDto(Id, "Sara", "sara@example.com", null, "ar", AccountStatus.Active, null, [], [new OrganizationRolesDto(OtherId, null, ["Finance"])], default));
        _organizations.GetNamesAsync(default!, default).ReturnsForAnyArgs(new Dictionary<Guid, LocalizedName> { [OtherId] = new("شركة", "Company") });
        var user = (await new GetUserQueryHandler(_reader, _organizations).Handle(new GetUserQuery(Id), Ct)).Data!;
        Assert.Equal("Company", Assert.Single(user.OrganizationRoles).OrganizationName!.En);
    }

    [Fact]
    public async Task UpdateUserCommandHandler_saves_the_profile()
    {
        var (editor, command) = (Substitute.For<IUserProfileEditor>(), new UpdateUserCommand(Id, "Sara", null, "ar"));
        Answer.IsDone(await new UpdateUserCommandHandler(editor).Handle(command, Ct));
        await editor.Received(1).UpdateAsync(command, Ct);
    }

    [Fact]
    public async Task CreateUserCommandHandler_creates_a_user_in_active_organizations_only()
    {
        var creator = Substitute.For<IUserCreator>();
        creator.CreateAsync(Samples.User, Ct).Returns(Id);
        var handler = new CreateUserCommandHandler(creator, _organizations);
        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(Samples.User, Ct));
        await creator.DidNotReceiveWithAnyArgs().CreateAsync(default!, default);

        _organizations.IsActiveAsync(Samples.User.OrganizationRoles[0].OrganizationId, Ct).Returns(true);
        Answer.IsCreated(Id, await handler.Handle(Samples.User, Ct));
    }

    [Fact]
    public async Task SetUserRolesCommandHandler_replaces_the_roles_and_ends_sessions_that_carry_the_old_ones()
    {
        var (roles, places, sessions) = (Substitute.For<IUserRoleAssigner>(), Substitute.For<IOrganizationRoleAssigner>(), Substitute.For<ISessionTerminator>());
        var (handler, command) = (new SetUserRolesCommandHandler(roles, places, _organizations, sessions), new SetUserRolesCommand(Id, ["Owner"], [new(OtherId, ["Finance"])]));
        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(command, Ct));
        await roles.DidNotReceiveWithAnyArgs().SetAsync(default, default!, default);
        await places.DidNotReceiveWithAnyArgs().SetAsync(default, default!, default);

        _organizations.IsActiveAsync(OtherId, Ct).Returns(true);
        Answer.IsDone(await handler.Handle(command, Ct));
        await roles.Received(1).SetAsync(Id, command.Roles, Ct);
        await places.Received(1).SetAsync(Id, command.OrganizationRoles, Ct);
        await sessions.Received(1).TerminateAllAsync(Id, SessionTerminationReason.SecurityRevocation, null, Ct);
    }

    [Theory]
    [InlineData(AccountStatus.Suspended, 1)]
    [InlineData(AccountStatus.Active, 0)]
    public async Task SetUserStatusCommandHandler_ends_the_sessions_of_a_suspended_user(AccountStatus status, int terminations)
    {
        var (changer, sessions) = (Substitute.For<IUserStatusChanger>(), Substitute.For<ISessionTerminator>());
        Answer.IsDone(await new SetUserStatusCommandHandler(changer, sessions, new SignedInUser()).Handle(new SetUserStatusCommand(Id, status, "Reason"), Ct));
        await changer.Received(1).ChangeAsync(Id, status, "Reason", Ct);
        await sessions.Received(terminations).TerminateAllAsync(Id, SessionTerminationReason.AdminTermination, null, Ct);
    }

    [Fact]
    public async Task SetUserStatusCommandHandler_does_not_let_you_suspend_yourself()
    {
        var changer = Substitute.For<IUserStatusChanger>();
        var handler = new SetUserStatusCommandHandler(changer, Substitute.For<ISessionTerminator>(), new SignedInUser());
        var error = await Assert.ThrowsAsync<BusinessRuleException>(() => handler.Handle(new SetUserStatusCommand(SignedInUser.User, AccountStatus.Suspended, "x"), Ct));
        Assert.Equal("user.cannot_change_own_status", error.Code);
        await changer.DidNotReceiveWithAnyArgs().ChangeAsync(default, default, default, default);
    }
}

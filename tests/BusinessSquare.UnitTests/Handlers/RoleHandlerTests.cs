using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.CreateRole;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.DeleteRole;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.SetRolePermissions;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Dtos;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Queries.ListRoles;
using BusinessSquare.Shared.Contracts;
using NSubstitute;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

public class RoleHandlerTests
{
    private static readonly Guid Id = Guid.NewGuid();
    private static readonly CancellationToken Ct = CancellationToken.None;

    private static readonly string[] Granted = [Permissions.Units.View];
    private readonly IRoleWriter _writer = Substitute.For<IRoleWriter>();

    [Fact]
    public async Task ListRolesQueryHandler_returns_the_roles()
    {
        var reader = Substitute.For<IRoleReader>();
        RoleDto[] roles = [new(Id, "Finance", true, true, Granted)];
        reader.ListAsync(Ct).Returns(roles);
        Assert.Same(roles, (await new ListRolesQueryHandler(reader).Handle(new ListRolesQuery(), Ct)).Data);
    }

    [Fact]
    public async Task CreateRoleCommandHandler_trims_the_name()
    {
        _writer.CreateAsync("Auditor", Granted, Ct).Returns(Id);
        Answer.IsCreated(Id, await new CreateRoleCommandHandler(_writer).Handle(new CreateRoleCommand(" Auditor ", Granted), Ct));
    }

    [Fact]
    public async Task SetRolePermissionsCommandHandler_replaces_the_permissions()
    {
        Answer.IsDone(await new SetRolePermissionsCommandHandler(_writer).Handle(new SetRolePermissionsCommand(Id, Granted), Ct));
        await _writer.Received(1).SetPermissionsAsync(Id, Granted, Ct);
    }

    [Fact]
    public async Task DeleteRoleCommandHandler_deletes_the_role()
    {
        Answer.IsDone(await new DeleteRoleCommandHandler(_writer).Handle(new DeleteRoleCommand(Id), Ct));
        await _writer.Received(1).DeleteAsync(Id, Ct);
    }
}

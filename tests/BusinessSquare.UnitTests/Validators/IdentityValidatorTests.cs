using BusinessSquare.Modules.Identity.Application.Common;
using BusinessSquare.Modules.Identity.Application.Features.Account.Commands.ChangePassword;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.RefreshToken;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Commands.SignIn;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Dtos;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.CreateRole;
using BusinessSquare.Modules.Identity.Application.Features.Roles.Commands.SetRolePermissions;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.CreateUser;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserRoles;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.SetUserStatus;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.UpdateUser;
using BusinessSquare.Modules.Identity.Application.Features.Users.Dtos;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Shared.Contracts;
using Xunit;

namespace BusinessSquare.UnitTests.Validators;

public class IdentityValidatorTests
{
    [Fact]
    public void SignInCommandValidator_needs_both_fields()
    {
        var valid = new SignInCommand("sara@example.com", "secret", new ClientInfo(null, null));
        Check.Accepts(new SignInCommandValidator(), valid);
        Check.Refuses(new SignInCommandValidator(), valid with { Email = "", Password = "" }, "Email", "Password");
        Check.Refuses(new SignInCommandValidator(), valid with { Password = Samples.TooLong }, "Password");
    }

    [Fact]
    public void RefreshTokenCommandValidator_needs_a_token()
    {
        Check.Accepts(new RefreshTokenCommandValidator(), new RefreshTokenCommand("token"));
        Check.Refuses(new RefreshTokenCommandValidator(), new RefreshTokenCommand(""), "RefreshToken");
    }

    [Fact]
    public void ChangePasswordCommandValidator_needs_a_different_password()
    {
        Check.Accepts(new ChangePasswordCommandValidator(), new ChangePasswordCommand("old", "new"));
        Check.Refuses(new ChangePasswordCommandValidator(), new ChangePasswordCommand("same", "same"), "NewPassword");
        Check.Refuses(new ChangePasswordCommandValidator(), new ChangePasswordCommand("", "new"), "CurrentPassword");
    }

    [Fact]
    public void CreateRoleCommandValidator_knows_the_permissions()
    {
        Check.Accepts(new CreateRoleCommandValidator(), new CreateRoleCommand("Auditor", [Permissions.Units.View]));
        Check.Refuses(new CreateRoleCommandValidator(), new CreateRoleCommand("", ["Units.Teleport"]), "Name", "Permissions[0]");
    }

    [Fact]
    public void SetRolePermissionsCommandValidator_knows_the_permissions()
    {
        Check.Accepts(new SetRolePermissionsCommandValidator(), new SetRolePermissionsCommand(Guid.NewGuid(), []));
        Check.Refuses(new SetRolePermissionsCommandValidator(), new SetRolePermissionsCommand(Guid.NewGuid(), ["Units.Teleport"]), "Permissions[0]");
    }

    [Fact]
    public void CreateUserCommandValidator_checks_every_field()
    {
        Check.Accepts(new CreateUserCommandValidator(), Samples.User);
        Check.Refuses(new CreateUserCommandValidator(),
            Samples.User with { FullName = "", Email = "nope", PreferredLanguage = "fr", Password = "", OrganizationRoles = [] },
            "FullName", "Email", "PreferredLanguage", "Password", "Roles");
    }

    [Fact]
    public void UpdateUserCommandValidator_needs_a_name_and_a_known_language()
    {
        Check.Accepts(new UpdateUserCommandValidator(), new UpdateUserCommand(Guid.NewGuid(), "Sara", null, "ar"));
        Check.Refuses(new UpdateUserCommandValidator(), new UpdateUserCommand(Guid.NewGuid(), "", new string('0', 31), "fr"), "FullName", "PhoneNumber", "PreferredLanguage");
    }

    [Fact]
    public void SetUserRolesCommandValidator_needs_a_role()
    {
        Check.Accepts(new SetUserRolesCommandValidator(), Choice(["Owner"]));
        Check.Refuses(new SetUserRolesCommandValidator(), Choice([]), "Roles");
    }

    private static SetUserRolesCommand Choice(string[] roles, params RolesInOrganization[] places) => new(Guid.NewGuid(), roles, places);

    [Fact]
    public void RoleSelectionValidator_needs_every_place_once_with_a_role()
    {
        var (validator, cairo, giza) = (new RoleSelectionValidator(), Guid.NewGuid(), Guid.NewGuid());
        Check.Accepts<IRoleSelection>(validator, Choice([], new(cairo, ["Finance", "OperationsManager"]), new(giza, ["Finance"])));
        Check.Refuses<IRoleSelection>(validator, Choice([], new(cairo, ["Finance"]), new(cairo, ["OperationsManager"])), "OrganizationRoles");
        Check.Refuses<IRoleSelection>(validator, Choice([], new RolesInOrganization(cairo, [])), "OrganizationRoles[0].Roles");
        Check.Refuses<IRoleSelection>(validator, Choice([], new RolesInOrganization(default, ["Finance"])), "OrganizationRoles[0].OrganizationId");
        Check.Refuses<IRoleSelection>(validator, Choice([], [null!]), "OrganizationRoles[0]");
        Check.Refuses<IRoleSelection>(validator, new SetUserRolesCommand(cairo, null!, null!), "Roles", "OrganizationRoles");
    }

    [Fact]
    public void SetUserStatusCommandValidator_needs_a_reason_to_suspend()
    {
        Check.Accepts(new SetUserStatusCommandValidator(), new SetUserStatusCommand(Guid.NewGuid(), AccountStatus.Active, null));
        Check.Refuses(new SetUserStatusCommandValidator(), new SetUserStatusCommand(Guid.NewGuid(), AccountStatus.Suspended, null), "Reason");
        Check.Refuses(new SetUserStatusCommandValidator(), new SetUserStatusCommand(Guid.NewGuid(), (AccountStatus)99, null), "Status");
    }
}

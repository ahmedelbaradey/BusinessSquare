using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.CreateUser;
using BusinessSquare.Modules.Identity.Domain;
using Microsoft.AspNetCore.Identity;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Users;

internal sealed class UserCreator(UserManager<User> users, IUserRoleAssigner roles, IOrganizationRoleAssigner organizationRoles) : IUserCreator
{
    public async Task<Guid> CreateAsync(CreateUserCommand command, CancellationToken ct)
    {
        var email = command.Email.Trim();
        if (await users.FindByEmailAsync(email) is not null)
            throw new ConflictException(UserErrorCodes.DuplicateEmail);

        var user = new User
        {
            UserName = email,
            Email = email,
            FullName = command.FullName.Trim(),
            PhoneNumber = command.PhoneNumber,
            PreferredLanguage = command.PreferredLanguage
        };
        var result = await users.CreateAsync(user, command.Password);
        // Someone else may have taken the email since it was looked up above.
        if (result.Errors.Any(x => x.Code.StartsWith("Duplicate", StringComparison.Ordinal))) throw new ConflictException(UserErrorCodes.DuplicateEmail);
        if (!result.Succeeded)
            throw new BusinessRuleException(result.Errors.Any(x => x.Code.StartsWith("Password", StringComparison.Ordinal)) ? AuthErrorCodes.WeakPassword : UserErrorCodes.Invalid);

        await roles.SetAsync(user.Id, command.Roles, ct);
        await organizationRoles.SetAsync(user.Id, command.OrganizationRoles, ct);
        return user.Id;
    }
}

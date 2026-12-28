using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Domain;
using Microsoft.AspNetCore.Identity;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Authentication;

internal sealed class PasswordService(UserManager<User> users, UserAuditTrail audit) : IPasswordService
{
    public async Task ChangeAsync(Guid userId, string currentPassword, string newPassword, CancellationToken ct)
    {
        var user = await users.FindByIdAsync(userId.ToString()) ?? throw new NotFoundException(UserErrorCodes.NotFound);
        var result = await users.ChangePasswordAsync(user, currentPassword, newPassword);
        if (!result.Succeeded)
            throw new BusinessRuleException(result.Errors.Any(x => x.Code == "PasswordMismatch") ? AuthErrorCodes.WrongPassword : AuthErrorCodes.WeakPassword);
        audit.RecordOwn(userId, "PasswordChanged", null);
    }
}

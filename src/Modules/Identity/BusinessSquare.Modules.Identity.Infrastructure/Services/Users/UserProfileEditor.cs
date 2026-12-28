using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.UpdateUser;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Users;

internal sealed class UserProfileEditor(IdentityModuleDbContext db, UserAuditTrail audit) : IUserProfileEditor
{
    public async Task UpdateAsync(UpdateUserCommand command, CancellationToken ct)
    {
        var user = await db.Users.SingleOrDefaultAsync(x => x.Id == command.Id, ct) ?? throw new NotFoundException(UserErrorCodes.NotFound);
        user.FullName = command.FullName.Trim();
        user.PhoneNumber = command.PhoneNumber;
        user.PreferredLanguage = command.PreferredLanguage;
        audit.RecordAdministration(user.Id, "ProfileChanged", null);
    }
}

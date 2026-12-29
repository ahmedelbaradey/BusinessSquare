using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Roles;

/// <summary>Finds roles by name and refuses those that cannot be held in the place asked for.</summary>
internal sealed class RoleFinder(IdentityModuleDbContext db)
{
    public async Task<IReadOnlyDictionary<string, Role>> FindAsync(IEnumerable<string> names, bool heldInOrganization, CancellationToken ct)
    {
        var wanted = names.Distinct().ToList();
        var roles = await db.Roles.Where(x => wanted.Contains(x.Name!)).ToDictionaryAsync(x => x.Name!, ct);
        if (roles.Count != wanted.Count) throw new NotFoundException(RoleErrorCodes.NotFound);
        if (roles.Keys.Any(x => SystemRoles.WithoutOrganization.Contains(x) == heldInOrganization))
            throw new BusinessRuleException(heldInOrganization ? RoleErrorCodes.BelongsToNoOrganization : RoleErrorCodes.NeedsOrganization);
        return roles;
    }
}

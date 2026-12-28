using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Users;

internal sealed class UserMembershipAssigner(IdentityModuleDbContext db, UserAuditTrail audit) : IUserMembershipAssigner
{
    public async Task SetAsync(Guid userId, IReadOnlyCollection<Guid> organizationIds, CancellationToken ct)
    {
        if (!await db.Users.AnyAsync(x => x.Id == userId, ct)) throw new NotFoundException(UserErrorCodes.NotFound);

        var current = await db.OrganizationMemberships.Where(x => x.UserId == userId).ToListAsync(ct);
        db.OrganizationMemberships.RemoveRange(current.Where(x => !organizationIds.Contains(x.OrganizationId)));
        db.OrganizationMemberships.AddRange(organizationIds.Distinct()
            .Where(o => current.All(x => x.OrganizationId != o))
            .Select(o => new OrganizationMembership { UserId = userId, OrganizationId = o }));
        audit.RecordAdministration(userId, "MembershipsChanged", $"{organizationIds.Count} organization(s)");
    }
}

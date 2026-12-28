using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Identity.Application.Common;

internal static class OrganizationDirectoryExtensions
{
    public static async Task EnsureActiveAsync(this IOrganizationDirectory organizations, IEnumerable<Guid> ids, CancellationToken ct)
    {
        foreach (var id in ids.Distinct())
            if (!await organizations.IsActiveAsync(id, ct))
                throw new NotFoundException(OrganizationErrorCodes.NotFound);
    }
}

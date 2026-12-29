using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Api.Middleware;

/// <summary>
/// Works out in which companies and branches a user may do what an endpoint does. Somebody can manage one branch and
/// only look at another, so having a permission somewhere is not enough: it counts only where it was given.
/// </summary>
internal sealed class OrganizationScopeResolver(IUserDirectory users, IOrganizationDirectory organizations)
{
    /// <summary>Nothing for an endpoint that names no permission, so forgetting one hides records instead of showing them.</summary>
    public async Task<IReadOnlyCollection<Guid>> ResolveAsync(Guid userId, IReadOnlyCollection<string> permissions, CancellationToken ct)
    {
        HashSet<Guid>? allowed = null;
        foreach (var permission in permissions)
        {
            var given = await users.GetOrganizationsWithAsync(permission, userId, ct);
            var covered = given.Count == 0 ? [] : (await organizations.ExpandToBranchesAsync(given, ct)).SelectMany(x => x).ToHashSet();
            if (allowed is null) allowed = covered;
            else allowed.IntersectWith(covered);
        }
        return allowed ?? [];
    }
}

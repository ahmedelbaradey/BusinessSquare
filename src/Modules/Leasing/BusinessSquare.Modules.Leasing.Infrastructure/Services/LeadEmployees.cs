using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

/// <summary>Who may take the requests of an organization: active employees who work on their own requests there (R37, R65).</summary>
internal sealed class LeadEmployees(IOrganizationDirectory organizations, IUserDirectory users)
{
    public async Task<IReadOnlyDictionary<Guid, UserProfile>> OfAsync(Guid organizationId, CancellationToken ct) =>
        await users.GetHoldersAsync(Permissions.Leads.ViewOwn, await organizations.GetWithCompanyAsync(organizationId, ct), ct);
}

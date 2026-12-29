using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;
using BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Repositories;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

/// <summary>Who may show the units of an organization: active employees who work with viewings there, their own or everybody's.</summary>
internal sealed class ViewingEmployees(LeadRepository leads, IOrganizationDirectory organizations, IUserDirectory users) : IViewingEmployees
{
    public async Task<IReadOnlyList<LeadEmployeeDto>> ListAsync(Guid leadId, CancellationToken ct)
    {
        var lead = await leads.FindAsync(leadId, ct) ?? throw new NotFoundException(LeadErrorCodes.NotFound);
        return [.. (await OfAsync(lead.OrganizationId, ct)).Select(x => new LeadEmployeeDto(x.Key, x.Value.FullName)).OrderBy(x => x.FullName, StringComparer.CurrentCulture)];
    }

    public async Task CheckAsync(Guid employeeId, Guid organizationId, CancellationToken ct)
    {
        if (!(await OfAsync(organizationId, ct)).ContainsKey(employeeId)) throw new BusinessRuleException(ViewingErrorCodes.EmployeeCannotShowIt);
    }

    private async Task<IReadOnlyDictionary<Guid, UserProfile>> OfAsync(Guid organizationId, CancellationToken ct)
    {
        var places = await organizations.GetWithCompanyAsync(organizationId, ct);
        var everybodys = await users.GetHoldersAsync(Permissions.Viewings.Manage, places, ct);
        var own = await users.GetHoldersAsync(Permissions.Viewings.ManageOwn, places, ct);
        return everybodys.UnionBy(own, x => x.Key).ToDictionary();
    }
}

using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

internal sealed class LeadNames(IPropertyDirectory properties, IUserDirectory users) : ILeadNames
{
    public async Task<IReadOnlyList<LeadListItemDto>> AddToAsync(IReadOnlyList<LeadListItemDto> leads, CancellationToken ct)
    {
        if (leads.Count == 0) return leads;
        var places = await properties.GetNamesAsync([.. leads.Select(x => x.PropertyId).Distinct()], ct);
        var employees = await users.GetProfilesAsync([.. leads.SelectMany(x => new[] { x.EmployeeId, x.ProposedEmployeeId }).OfType<Guid>().Distinct()], ct);
        return [.. leads.Select(x => x with
        {
            Property = places.GetValueOrDefault(x.PropertyId), EmployeeName = NameOf(x.EmployeeId, employees), ProposedEmployeeName = NameOf(x.ProposedEmployeeId, employees)
        })];
    }

    public async Task<LeadDto> AddToAsync(LeadDto lead, CancellationToken ct)
    {
        var places = await properties.GetNamesAsync([lead.PropertyId], ct);
        var employees = await users.GetProfilesAsync([.. new[] { lead.EmployeeId, lead.ProposedEmployeeId }.OfType<Guid>()], ct);
        return lead with
        {
            Property = places.GetValueOrDefault(lead.PropertyId), EmployeeName = NameOf(lead.EmployeeId, employees), ProposedEmployeeName = NameOf(lead.ProposedEmployeeId, employees)
        };
    }

    private static string? NameOf(Guid? id, IReadOnlyDictionary<Guid, UserProfile> employees) => id is { } known ? employees.GetValueOrDefault(known)?.FullName : null;
}

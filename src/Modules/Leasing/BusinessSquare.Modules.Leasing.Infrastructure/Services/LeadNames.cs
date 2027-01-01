using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

internal sealed class LeadNames(IPropertyDirectory properties, IUserDirectory users) : ILeadNames
{
    public async Task<IReadOnlyList<LeadListItemDto>> AddToAsync(IReadOnlyList<LeadListItemDto> leads, CancellationToken ct)
    {
        if (leads.Count == 0) return leads;
        var places = await properties.GetNamesAsync([.. leads.Select(x => x.PropertyId).OfType<Guid>().Distinct()], ct);
        var employees = await users.GetProfilesAsync([.. leads.SelectMany(x => new[] { x.EmployeeId, x.ProposedEmployeeId }).OfType<Guid>().Distinct()], ct);
        return [.. leads.Select(x => x with
        {
            Property = NameOf(x.PropertyId, places), EmployeeName = NameOf(x.EmployeeId, employees), ProposedEmployeeName = NameOf(x.ProposedEmployeeId, employees)
        })];
    }

    public async Task<LeadDto> AddToAsync(LeadDto lead, CancellationToken ct)
    {
        var places = await properties.GetNamesAsync([.. new[] { lead.PropertyId }.OfType<Guid>()], ct);
        var employees = await users.GetProfilesAsync([.. new[] { lead.EmployeeId, lead.ProposedEmployeeId }.OfType<Guid>()], ct);
        return lead with
        {
            Property = NameOf(lead.PropertyId, places), EmployeeName = NameOf(lead.EmployeeId, employees), ProposedEmployeeName = NameOf(lead.ProposedEmployeeId, employees)
        };
    }

    private static LocalizedName? NameOf(Guid? id, IReadOnlyDictionary<Guid, LocalizedName> places) => id is { } known ? places.GetValueOrDefault(known) : null;
    private static string? NameOf(Guid? id, IReadOnlyDictionary<Guid, UserProfile> employees) => id is { } known ? employees.GetValueOrDefault(known)?.FullName : null;
}

using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Repositories;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

/// <summary>The CRM keeps one employee per deal, so all requests in a deal belong to the same person.</summary>
internal sealed class DealAssigner(LeadRepository leads, LeadEmployees employees, ViewingHandOver viewings, IUserDirectory users, ICrmDeals deals)
{
    /// <summary>The CRM hears about it first, and only then does the assignment count here (R37).</summary>
    public async Task AssignAsync(Lead lead, string dealId, Guid employeeId, CancellationToken ct)
    {
        var employee = (await users.GetProfilesAsync([employeeId], ct))[employeeId];
        await deals.AssignAsync(dealId, employee, ct);
        var others = await leads.ListOthersOfDealAsync(lead.Id, dealId, ct);
        foreach (var request in others.Prepend(lead))
        {
            await viewings.MoveAsync(request, employeeId, ct);
            request.ConfirmEmployee(employeeId);
        }
    }

    /// <summary>A request that joins a deal goes to whoever already has it, as long as they still work there.</summary>
    public async Task TakeOverAsync(Lead lead, string dealId, CancellationToken ct)
    {
        if (lead.EmployeeId is not null || lead.ProposedEmployeeId is not null) return;
        var current = (await leads.ListOthersOfDealAsync(lead.Id, dealId, ct)).Select(x => x.EmployeeId).FirstOrDefault(x => x is not null);
        if (current is { } employeeId && (await employees.OfAsync(lead.OrganizationId, ct)).ContainsKey(employeeId)) lead.ConfirmEmployee(employeeId);
    }
}

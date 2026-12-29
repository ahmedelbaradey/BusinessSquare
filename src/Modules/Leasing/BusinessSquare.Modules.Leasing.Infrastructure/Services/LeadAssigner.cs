using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;
using BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Repositories;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

internal sealed class LeadAssigner(LeadRepository leads, LeadDeliveryRepository deliveries, LeadEmployees employees, TimeProvider clock) : ILeadAssigner
{
    public async Task<IReadOnlyList<LeadEmployeeDto>> ListEmployeesAsync(Guid leadId, CancellationToken ct)
    {
        var lead = await leads.FindAsync(leadId, ct) ?? throw new NotFoundException(LeadErrorCodes.NotFound);
        return [.. (await employees.OfAsync(lead.OrganizationId, ct)).Select(x => new LeadEmployeeDto(x.Key, x.Value.FullName)).OrderBy(x => x.FullName, StringComparer.CurrentCulture)];
    }

    public async Task ProposeAsync(Guid leadId, Guid employeeId, uint version, CancellationToken ct)
    {
        var lead = await leads.FindLockedAsync(leadId, ct) ?? throw new NotFoundException(LeadErrorCodes.NotFound);
        leads.ExpectVersion(lead, version);
        if (!(await employees.OfAsync(lead.OrganizationId, ct)).ContainsKey(employeeId)) throw new BusinessRuleException(LeadErrorCodes.EmployeeCannotTakeIt);
        lead.ProposeEmployee(employeeId);
        (await deliveries.GetAsync(leadId, ct)).Wake(clock.GetUtcNow());
    }
}

using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Repositories;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

internal sealed class ViewingPlanner(
    LeadRepository leads, ViewingRepository viewings, LeadDeliveryRepository deliveries, ViewingEmployees employees, TimeProvider clock) : IViewingPlanner
{
    public async Task<Guid> PlanAsync(Guid leadId, DateTimeOffset startsAt, Guid employeeId, CancellationToken ct)
    {
        var lead = await leads.FindLockedAsync(leadId, ct) ?? throw new NotFoundException(LeadErrorCodes.NotFound);
        await employees.CheckAsync(employeeId, lead.OrganizationId, ct);
        return await PlanAsync(lead, startsAt, employeeId, ct);
    }

    public async Task<Guid> PlanOwnAsync(Guid leadId, DateTimeOffset startsAt, Guid employeeId, CancellationToken ct)
    {
        var lead = await leads.FindLockedAsync(leadId, ct);
        if (lead is null || lead.EmployeeId != employeeId) throw new NotFoundException(LeadErrorCodes.NotFound);
        return await PlanAsync(lead, startsAt, employeeId, ct);
    }

    public async Task RescheduleAsync(Guid id, DateTimeOffset startsAt, Guid employeeId, uint version, CancellationToken ct)
    {
        var viewing = await FindAsync(id, null, ct);
        // Whoever has it already may keep it, even when they could not be chosen any more.
        if (employeeId != viewing.EmployeeId) await employees.CheckAsync(employeeId, viewing.OrganizationId, ct);
        await RescheduleAsync(viewing, startsAt, employeeId, version, ct);
    }

    public async Task RescheduleOwnAsync(Guid id, DateTimeOffset startsAt, Guid employeeId, uint version, CancellationToken ct)
    {
        var viewing = await FindAsync(id, employeeId, ct);
        await RescheduleAsync(viewing, startsAt, viewing.EmployeeId, version, ct);
    }

    private async Task<Guid> PlanAsync(Lead lead, DateTimeOffset startsAt, Guid employeeId, CancellationToken ct)
    {
        if (await viewings.HasPlannedAsync(lead.Id, ct)) throw new BusinessRuleException(ViewingErrorCodes.AlreadyPlanned);
        var viewing = Viewing.Plan(lead, startsAt, employeeId, clock.GetUtcNow());
        viewings.Add(viewing);
        await ReportAsync(lead.Id, ct);
        return viewing.Id;
    }

    private async Task RescheduleAsync(Viewing viewing, DateTimeOffset startsAt, Guid employeeId, uint version, CancellationToken ct)
    {
        viewings.ExpectVersion(viewing, version);
        viewing.Reschedule(startsAt, employeeId, clock.GetUtcNow());
        await ReportAsync(viewing.LeadId, ct);
    }

    private async Task<Viewing> FindAsync(Guid id, Guid? employeeId, CancellationToken ct) =>
        await viewings.FindLockedAsync(id, employeeId, ct) ?? throw new NotFoundException(ViewingErrorCodes.NotFound);

    private async Task ReportAsync(Guid leadId, CancellationToken ct) => (await deliveries.GetAsync(leadId, ct)).ReportViewings(clock.GetUtcNow());
}

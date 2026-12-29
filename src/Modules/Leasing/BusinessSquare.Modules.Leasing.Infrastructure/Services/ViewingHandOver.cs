using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Repositories;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

/// <summary>
/// When a request goes from one employee to another, so does the viewing the first one was going to do. A viewing that somebody
/// else does for them stays as it is.
/// </summary>
internal sealed class ViewingHandOver(ViewingRepository viewings, LeadDeliveryRepository deliveries, TimeProvider clock)
{
    public async Task MoveAsync(Lead lead, Guid employeeId, CancellationToken ct)
    {
        if (lead.EmployeeId is null || lead.EmployeeId == employeeId) return;
        var planned = (await viewings.ListOfLeadAsync(lead.Id, ct)).Where(x => x.Status == ViewingStatus.Confirmed && x.EmployeeId == lead.EmployeeId).ToList();
        if (planned.Count == 0) return;
        foreach (var viewing in planned) viewing.HandOver(employeeId);
        (await deliveries.GetAsync(lead.Id, ct)).ReportViewings(clock.GetUtcNow());
    }
}

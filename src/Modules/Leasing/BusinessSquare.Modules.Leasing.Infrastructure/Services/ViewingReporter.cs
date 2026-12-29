using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Repositories;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

/// <summary>Tells the CRM how the viewings of a request stand (R13). Telling it the same thing twice does no harm.</summary>
internal sealed class ViewingReporter(ViewingRepository viewings, IUserDirectory users, ICrmDeals deals)
{
    public async Task ReportAsync(Guid leadId, string dealId, CancellationToken ct)
    {
        var all = await viewings.ListOfLeadAsync(leadId, ct);
        var employees = await users.GetProfilesAsync([.. all.Select(x => x.EmployeeId).Distinct()], ct);
        foreach (var x in all)
            await deals.RecordViewingAsync(dealId, new CrmViewing(x.Id, x.StartsAt, employees.GetValueOrDefault(x.EmployeeId)?.Email, x.Status, x.Outcome), ct);
    }
}

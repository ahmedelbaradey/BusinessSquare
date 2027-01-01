using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Crm;

internal sealed class UnconnectedCrmDeals : ICrmDeals
{
    public Task<string?> FindOpenAsync(string contactId, Guid? unitId, CancellationToken ct) => throw NotConnected();
    public Task<string> CreateAsync(string contactId, CrmDeal deal, CancellationToken ct) => throw NotConnected();
    public Task RecordRequestAsync(string dealId, CrmRequest request, CancellationToken ct) => throw NotConnected();
    public Task RecordViewingAsync(string dealId, CrmViewing viewing, CancellationToken ct) => throw NotConnected();
    public Task AssignAsync(string dealId, UserProfile employee, CancellationToken ct) => throw NotConnected();

    private static CrmUnavailableException NotConnected() => new(DeliveryProblem.NotConnected);
}

using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Crm;

internal sealed class UnconnectedCrmContacts : ICrmContacts
{
    public Task<CrmContact?> FindByPhoneAsync(string phone, CancellationToken ct) => throw NotConnected();
    public Task<CrmContact?> FindByEmailAsync(string email, CancellationToken ct) => throw NotConnected();
    public Task<CrmContact?> FindAsync(string id, CancellationToken ct) => throw NotConnected();
    public Task<string> CreateAsync(CrmPerson person, CancellationToken ct) => throw NotConnected();
    public Task UpdateAsync(string id, CrmPerson person, CancellationToken ct) => throw NotConnected();

    private static CrmUnavailableException NotConnected() => new(DeliveryProblem.NotConnected);
}

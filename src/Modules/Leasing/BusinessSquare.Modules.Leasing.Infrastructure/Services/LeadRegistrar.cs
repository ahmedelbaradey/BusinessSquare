using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Repositories;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

/// <summary>Keeps a request before anything is sent to the CRM (R06), and only once however often its form is sent.</summary>
internal sealed class LeadRegistrar(LeadRepository leads, LeadDeliveryRepository deliveries, TimeProvider clock)
{
    /// <param name="create">Makes the request with the reference it is given.</param>
    public async Task<string> SaveOnceAsync(Guid submissionId, Func<string, Task<Lead>> create, CancellationToken ct)
    {
        if (await leads.FindReferenceAsync(submissionId, ct) is { } earlier) return earlier;
        var lead = await create(LeadReference.New());
        leads.Add(lead);
        deliveries.Add(new LeadDelivery(lead.Id, clock.GetUtcNow()));
        return lead.Reference;
    }
}

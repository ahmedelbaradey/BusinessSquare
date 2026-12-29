using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Repositories;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

internal sealed class LeadContactChooser(LeadRepository leads, LeadDeliveryRepository deliveries, ICrmContacts contacts, TimeProvider clock) : ILeadContactChooser
{
    public async Task<IReadOnlyList<CrmContact>> ListAsync(Guid leadId, CancellationToken ct)
    {
        _ = await leads.FindAsync(leadId, ct) ?? throw new NotFoundException(LeadErrorCodes.NotFound);
        var delivery = await deliveries.GetAsync(leadId, ct);
        if (delivery.Status != DeliveryStatus.NeedsContactChoice) return [];
        try
        {
            var options = new List<CrmContact>();
            foreach (var id in new[] { delivery.PhoneContactId, delivery.EmailContactId }.OfType<string>())
                if (await contacts.FindAsync(id, ct) is { } contact) options.Add(contact);
            return options;
        }
        catch (CrmUnavailableException)
        {
            throw new ServiceUnavailableException(LeadErrorCodes.CrmUnavailable);
        }
    }

    public async Task ChooseAsync(Guid leadId, string contactId, CancellationToken ct)
    {
        _ = await leads.FindLockedAsync(leadId, ct) ?? throw new NotFoundException(LeadErrorCodes.NotFound);
        (await deliveries.GetAsync(leadId, ct)).ChooseContact(contactId, clock.GetUtcNow());
    }
}

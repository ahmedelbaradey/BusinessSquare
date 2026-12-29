using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Modules.Leasing.Infrastructure.Crm;
using BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

/// <summary>
/// Brings the CRM up to date with one request. Every step first looks whether it was already done, so a try that broke off
/// halfway can simply be repeated.
/// </summary>
internal sealed class LeadDeliverer(
    LeadRepository leads, LeadDeliveryRepository deliveries, ContactMatcher contacts, DealKeeper deals, DealAssigner assigner, ViewingReporter viewings,
    IOptions<CrmOptions> options, TimeProvider clock, ILogger<LeadDeliverer> logger) : ILeadDeliverer
{
    public async Task DeliverAsync(Guid leadId, CancellationToken ct)
    {
        var lead = await leads.FindLockedAsync(leadId, ct) ?? throw new NotFoundException(LeadErrorCodes.NotFound);
        var delivery = await deliveries.GetAsync(leadId, ct);
        if (delivery.NextTryAt is null) return;
        try
        {
            await BringUpToDateAsync(lead, delivery, ct);
        }
        catch (CrmUnavailableException e)
        {
            Postpone(delivery, e.Problem);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            logger.LogError(e, "Delivering request {LeadId} to the CRM failed", leadId);
            Postpone(delivery, DeliveryProblem.Unexpected);
        }
    }

    public async Task HurryAsync(Guid leadId, CancellationToken ct)
    {
        _ = await leads.FindLockedAsync(leadId, ct) ?? throw new NotFoundException(LeadErrorCodes.NotFound);
        var delivery = await deliveries.GetAsync(leadId, ct);
        if (delivery.NextTryAt is null) throw new BusinessRuleException(LeadErrorCodes.NothingToSend);
        delivery.Wake(clock.GetUtcNow());
    }

    private async Task BringUpToDateAsync(Lead lead, LeadDelivery delivery, CancellationToken ct)
    {
        if (delivery.Status == DeliveryStatus.Waiting)
        {
            var match = await contacts.MatchAsync(lead, delivery.ContactId, ct);
            if (match.ContactId is not { } contactId)
            {
                delivery.AskForContact(match.PhoneContactId!, match.EmailContactId!);
                return;
            }
            var dealId = await deals.AddRequestAsync(contactId, lead, ct);
            delivery.Deliver(contactId, dealId);
            await assigner.TakeOverAsync(lead, dealId, ct);
        }
        if (lead.ProposedEmployeeId is { } employeeId) await assigner.AssignAsync(lead, delivery.DealId!, employeeId, ct);
        if (delivery.HasViewingsToReport) await viewings.ReportAsync(lead.Id, delivery.DealId!, ct);
        delivery.Rest();
    }

    private void Postpone(LeadDelivery delivery, DeliveryProblem problem) =>
        delivery.Postpone(problem, clock.GetUtcNow() + options.Value.WaitAfter(delivery.Attempts));
}

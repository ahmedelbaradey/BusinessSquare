using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

namespace BusinessSquare.Modules.Leasing.Domain;

/// <summary>
/// The way of one request to the CRM: what is still to be done, when to try again and which records it became there.
/// Kept apart from the request itself, which does not change when the CRM is slow.
/// </summary>
public sealed class LeadDelivery
{
    private LeadDelivery() { }

    public LeadDelivery(Guid leadId, DateTimeOffset now) => (LeadId, NextTryAt) = (leadId, now);

    public Guid LeadId { get; private init; }
    public DeliveryStatus Status { get; private set; } = DeliveryStatus.Waiting;
    public int Attempts { get; private set; }
    public DeliveryProblem? Problem { get; private set; }

    /// <summary>Null when there is nothing to send.</summary>
    public DateTimeOffset? NextTryAt { get; private set; }

    public string? ContactId { get; private set; }
    public string? DealId { get; private set; }

    /// <summary>The two contacts to choose from.</summary>
    public string? PhoneContactId { get; private set; }
    public string? EmailContactId { get; private set; }

    /// <summary>The CRM has yet to hear about a change to the viewings.</summary>
    public bool HasViewingsToReport { get; private set; }

    public void ReportViewings(DateTimeOffset now)
    {
        HasViewingsToReport = true;
        Wake(now);
    }

    /// <summary>There is something new to send, or someone asks to try again now.</summary>
    public void Wake(DateTimeOffset now)
    {
        if (Status != DeliveryStatus.NeedsContactChoice) (Attempts, NextTryAt) = (0, now);
    }

    public void Postpone(DeliveryProblem problem, DateTimeOffset nextTryAt)
    {
        Attempts++;
        (Problem, NextTryAt) = (problem, nextTryAt);
    }

    public void AskForContact(string phoneContactId, string emailContactId)
    {
        Status = DeliveryStatus.NeedsContactChoice;
        (PhoneContactId, EmailContactId) = (phoneContactId, emailContactId);
        (Attempts, Problem, NextTryAt) = (0, null, null);
    }

    public void ChooseContact(string contactId, DateTimeOffset now)
    {
        if (Status != DeliveryStatus.NeedsContactChoice) throw new BusinessRuleException(LeadErrorCodes.NoContactToChoose);
        if (contactId != PhoneContactId && contactId != EmailContactId) throw new BusinessRuleException(LeadErrorCodes.NotOneOfTheContacts);
        (Status, ContactId) = (DeliveryStatus.Waiting, contactId);
        Wake(now);
    }

    public void Deliver(string contactId, string dealId) => (Status, ContactId, DealId) = (DeliveryStatus.Delivered, contactId, dealId);

    public void Rest() => (Attempts, Problem, NextTryAt, HasViewingsToReport) = (0, null, null, false);
}

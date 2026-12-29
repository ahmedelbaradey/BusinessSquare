namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

public interface ILeadDeliverer
{
    /// <summary>Tells the CRM whatever it does not know yet about a request. A failure is noted and tried again later.</summary>
    Task DeliverAsync(Guid leadId, CancellationToken ct);

    /// <summary>Does not wait for the next planned attempt.</summary>
    Task HurryAsync(Guid leadId, CancellationToken ct);
}

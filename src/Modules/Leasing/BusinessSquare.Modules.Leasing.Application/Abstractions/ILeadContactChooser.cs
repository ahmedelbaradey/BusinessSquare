namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

public interface ILeadContactChooser
{
    /// <summary>The contacts to choose from, or none when there is nothing to choose.</summary>
    Task<IReadOnlyList<CrmContact>> ListAsync(Guid leadId, CancellationToken ct);
    Task ChooseAsync(Guid leadId, string contactId, CancellationToken ct);
}

using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

/// <summary>Deals in the CRM. Every call may throw <see cref="CrmUnavailableException"/>.</summary>
public interface ICrmDeals
{
    /// <summary>The contact's deal about this unit, or about no unit in particular, that is neither won nor lost.</summary>
    Task<string?> FindOpenAsync(string contactId, Guid? unitId, CancellationToken ct);
    Task<string> CreateAsync(string contactId, CrmDeal deal, CancellationToken ct);

    /// <summary>Adds the request to the deal's history. Adding the same reference again changes nothing.</summary>
    Task RecordRequestAsync(string dealId, CrmRequest request, CancellationToken ct);

    /// <summary>Adds the viewing to the deal, or changes it there. A confirmed viewing also moves an early deal to the stage "Visit" (R13).</summary>
    Task RecordViewingAsync(string dealId, CrmViewing viewing, CancellationToken ct);
    Task AssignAsync(string dealId, UserProfile employee, CancellationToken ct);
}

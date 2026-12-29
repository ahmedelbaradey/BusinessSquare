namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

/// <summary>People in the CRM. Every call may throw <see cref="CrmUnavailableException"/>.</summary>
public interface ICrmContacts
{
    Task<CrmContact?> FindByPhoneAsync(string phone, CancellationToken ct);
    Task<CrmContact?> FindByEmailAsync(string email, CancellationToken ct);
    Task<CrmContact?> FindAsync(string id, CancellationToken ct);
    Task<string> CreateAsync(CrmPerson person, CancellationToken ct);
    Task UpdateAsync(string id, CrmPerson person, CancellationToken ct);
}

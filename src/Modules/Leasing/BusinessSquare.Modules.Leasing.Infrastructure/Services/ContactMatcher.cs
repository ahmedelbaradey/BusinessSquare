using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

/// <summary>
/// Rule R07: the phone number decides, then the email. A known contact is completed, never overwritten: anyone can type somebody
/// else's number, and what they typed is kept with the request.
/// </summary>
internal sealed class ContactMatcher(ICrmContacts contacts)
{
    /// <param name="chosenId">The contact an employee has chosen, if they had to.</param>
    public async Task<ContactMatch> MatchAsync(Lead lead, string? chosenId, CancellationToken ct)
    {
        if (chosenId is not null) return new ContactMatch(chosenId);

        var byPhone = await contacts.FindByPhoneAsync(lead.Phone, ct);
        var byEmail = lead.Email is null ? null : await contacts.FindByEmailAsync(lead.Email, ct);
        if (byPhone is not null && byEmail is not null && byPhone.Id != byEmail.Id) return new ContactMatch(null, byPhone.Id, byEmail.Id);

        var typed = new CrmPerson(lead.Name, lead.Phone, lead.Email, lead.Company);
        if ((byPhone ?? byEmail) is not { } known) return new ContactMatch(await contacts.CreateAsync(typed, ct));

        var completed = known.Person with { Phone = known.Person.Phone ?? typed.Phone, Email = known.Person.Email ?? typed.Email, Company = known.Person.Company ?? typed.Company };
        if (completed != known.Person) await contacts.UpdateAsync(known.Id, completed, ct);
        return new ContactMatch(known.Id);
    }
}

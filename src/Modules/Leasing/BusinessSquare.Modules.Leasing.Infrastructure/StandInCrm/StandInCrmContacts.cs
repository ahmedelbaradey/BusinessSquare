using System.Linq.Expressions;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Leasing.Infrastructure.StandInCrm;

internal sealed class StandInCrmContacts(StandInCrmDatabase database) : ICrmContacts
{
    public Task<CrmContact?> FindByPhoneAsync(string phone, CancellationToken ct) => FindAsync(x => x.Phone == phone, ct);

    public Task<CrmContact?> FindByEmailAsync(string email, CancellationToken ct)
    {
        var plain = Plain(email);
        return FindAsync(x => x.Email == plain, ct);
    }

    public Task<CrmContact?> FindAsync(string id, CancellationToken ct) => FindAsync(x => x.Id == id, ct);

    public async Task<string> CreateAsync(CrmPerson person, CancellationToken ct)
    {
        var contact = new StandInContact { Id = $"contact-{Guid.CreateVersion7():N}", Name = person.Name };
        Fill(contact, person);
        await database.SaveAsync(db =>
        {
            db.Add(contact);
            return Task.CompletedTask;
        }, ct);
        return contact.Id;
    }

    public Task UpdateAsync(string id, CrmPerson person, CancellationToken ct) =>
        database.SaveAsync(async db => Fill(await db.Contacts.SingleAsync(x => x.Id == id, ct), person), ct);

    private Task<CrmContact?> FindAsync(Expression<Func<StandInContact, bool>> which, CancellationToken ct) => database.AskAsync(async db =>
        await db.Contacts.AsNoTracking().SingleOrDefaultAsync(which, ct) is { } x ? new CrmContact(x.Id, new CrmPerson(x.Name, x.Phone, x.Email, x.Company)) : null);

    private static void Fill(StandInContact contact, CrmPerson person) =>
        (contact.Name, contact.Phone, contact.Email, contact.Company) = (person.Name, person.Phone, person.Email is null ? null : Plain(person.Email), person.Company);

    /// <summary>The same address, however it is capitalized.</summary>
    private static string Plain(string email) => email.Trim().ToLowerInvariant();
}

using System.Text.Json;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Leasing.Infrastructure.StandInCrm;

internal sealed class StandInCrmDeals(StandInCrmDatabase database) : ICrmDeals
{
    public Task<string?> FindOpenAsync(string contactId, Guid? unitId, CancellationToken ct) => database.AskAsync(db =>
        db.Deals.Where(x => x.ContactId == contactId && x.UnitId == unitId && x.Stage != StandInDealStage.Won && x.Stage != StandInDealStage.Lost)
            .OrderBy(x => x.Id).Select(x => x.Id).FirstOrDefaultAsync(ct));

    public async Task<string> CreateAsync(string contactId, CrmDeal deal, CancellationToken ct)
    {
        var id = $"deal-{Guid.CreateVersion7():N}";
        await database.SaveAsync(db =>
        {
            db.Add(new StandInDeal
            {
                Id = id, ContactId = contactId, UnitId = deal.UnitId, UnitCode = deal.UnitCode, Property = deal.Property?.En, Branch = deal.Branch?.En,
                Source = deal.Source.ToString(), UtmSource = deal.UtmSource, UtmMedium = deal.UtmMedium, UtmCampaign = deal.UtmCampaign, Stage = StandInDealStage.New
            });
            return Task.CompletedTask;
        }, ct);
        return id;
    }

    public Task RecordRequestAsync(string dealId, CrmRequest request, CancellationToken ct) => database.SaveAsync(async db =>
    {
        if (await db.Activities.AnyAsync(x => x.Reference == request.Reference, ct)) return;
        db.Add(new StandInActivity { Reference = request.Reference, DealId = dealId, SentAt = request.SentAt, Request = JsonSerializer.Serialize(request) });
    }, ct);

    public Task RecordViewingAsync(string dealId, CrmViewing viewing, CancellationToken ct) => database.SaveAsync(async db =>
    {
        var known = await db.Viewings.SingleOrDefaultAsync(x => x.Id == viewing.ViewingId, ct);
        if (known is null) db.Add(known = new StandInViewing { Id = viewing.ViewingId, DealId = dealId, StartsAt = viewing.StartsAt, Status = viewing.Status });
        (known.StartsAt, known.EmployeeEmail, known.Status, known.Outcome) = (viewing.StartsAt, viewing.EmployeeEmail, viewing.Status, viewing.Outcome);

        var deal = await db.Deals.SingleAsync(x => x.Id == dealId, ct);
        if (viewing.Status != ViewingStatus.Cancelled && deal.Stage is StandInDealStage.New or StandInDealStage.Qualified) deal.Stage = StandInDealStage.Visit;
    }, ct);

    public Task AssignAsync(string dealId, UserProfile employee, CancellationToken ct) =>
        database.SaveAsync(async db => (await db.Deals.SingleAsync(x => x.Id == dealId, ct)).EmployeeEmail = employee.Email, ct);
}

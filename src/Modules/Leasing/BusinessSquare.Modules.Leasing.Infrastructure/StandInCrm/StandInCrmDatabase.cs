using System.Data.Common;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Leasing.Infrastructure.StandInCrm;

/// <summary>Lets the stand-in fail the way a remote system does.</summary>
internal sealed class StandInCrmDatabase(StandInCrmDbContext db)
{
    public async Task<T> AskAsync<T>(Func<StandInCrmDbContext, Task<T>> question)
    {
        try
        {
            return await question(db);
        }
        catch (Exception e) when (e is DbException or DbUpdateException or InvalidOperationException { InnerException: DbException })
        {
            db.ChangeTracker.Clear();
            throw new CrmUnavailableException(DeliveryProblem.Unavailable, e);
        }
    }

    public Task SaveAsync(Func<StandInCrmDbContext, Task> change, CancellationToken ct) => AskAsync(async x =>
    {
        await change(x);
        return await x.SaveChangesAsync(ct);
    });
}

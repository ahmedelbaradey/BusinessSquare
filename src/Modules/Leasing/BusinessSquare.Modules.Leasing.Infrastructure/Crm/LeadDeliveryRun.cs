using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.DeliverLead;
using BusinessSquare.Modules.Leasing.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Crm;

/// <summary>Sends every request whose time has come. Only one server at a time does this, so nobody becomes two contacts.</summary>
public sealed class LeadDeliveryRun(IServiceScopeFactory scopes, TimeProvider clock, ILogger<LeadDeliveryRun> logger)
{
    private const int AtOnce = 50;

    /// <returns>How many requests were tried.</returns>
    public async Task<int> RunAsync(CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<LeasingDbContext>();
        await using var turn = await db.Database.BeginTransactionAsync(ct);
        if (!await db.Database.SqlQuery<bool>($"SELECT pg_try_advisory_xact_lock(hashtextextended('lead-delivery', 0)) AS \"Value\"").SingleAsync(ct)) return 0;

        var now = clock.GetUtcNow();
        var due = await db.Deliveries.Where(x => x.NextTryAt <= now).OrderBy(x => x.NextTryAt).Select(x => x.LeadId).Take(AtOnce).ToListAsync(ct);
        foreach (var leadId in due)
        {
            try
            {
                await DeliverAsync(leadId, ct);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                // The others must not wait behind it.
                logger.LogError(e, "Request {LeadId} could not be sent to the CRM; the next run tries again", leadId);
            }
        }
        return due.Count;
    }

    private async Task DeliverAsync(Guid leadId, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        // There is no signed-in user here. The job works for every company, on the one request it was given.
        scope.ServiceProvider.GetRequiredService<AccessScope>().GrantUnrestricted();
        await scope.ServiceProvider.GetRequiredService<ISender>().Send(new DeliverLeadCommand(leadId), ct);
    }
}

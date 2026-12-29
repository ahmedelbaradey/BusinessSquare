using BusinessSquare.Modules.Leasing.Domain;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Repositories;

internal sealed class LeadDeliveryRepository(LeasingDbContext db)
{
    public void Add(LeadDelivery delivery) => db.Add(delivery);

    /// <summary>Every request has one. Look for the request first: that is what decides whether the caller may see it.</summary>
    public Task<LeadDelivery> GetAsync(Guid leadId, CancellationToken ct) => db.Deliveries.SingleAsync(x => x.LeadId == leadId, ct);
}

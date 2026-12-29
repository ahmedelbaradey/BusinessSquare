using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Modules.Inventory.Infrastructure.Persistence;
using BusinessSquare.Shared.Contracts;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Services;

internal sealed class PublishedUnitDirectory(InventoryDbContext db, IPublicPropertyDirectory properties) : IPublishedUnitDirectory
{
    public async Task<PublishedUnit?> FindAsync(Guid unitId, CancellationToken ct)
    {
        var unit = await db.Units.IgnoreQueryFilters([ModuleDbContext.ScopeFilter]).Where(x => x.Id == unitId && x.PublicationStatus == PublicationStatus.Published)
            .Select(x => new PublishedUnit(x.Id, x.Code, x.PropertyId, x.OperatorOrganizationId)).SingleOrDefaultAsync(ct);
        return unit is not null && (await properties.GetActiveAsync(ct)).ContainsKey(unit.PropertyId) ? unit : null;
    }
}

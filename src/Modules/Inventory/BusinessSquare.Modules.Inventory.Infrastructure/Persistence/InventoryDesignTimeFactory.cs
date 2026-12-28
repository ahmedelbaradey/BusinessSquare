using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Persistence;

internal sealed class InventoryDesignTimeFactory() : DesignTimeFactory<InventoryDbContext>(InventoryDbContext.Schema)
{
    protected override InventoryDbContext Create(DbContextOptions<InventoryDbContext> options) => new(options, new AccessScope());
}

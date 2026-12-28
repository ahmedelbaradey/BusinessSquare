using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Persistence;

internal sealed class OwnershipDesignTimeFactory() : DesignTimeFactory<OwnershipDbContext>(OwnershipDbContext.Schema)
{
    protected override OwnershipDbContext Create(DbContextOptions<OwnershipDbContext> options) => new(options, new AccessScope());
}

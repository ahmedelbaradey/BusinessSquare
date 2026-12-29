using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Persistence;

internal sealed class LeasingDesignTimeFactory() : DesignTimeFactory<LeasingDbContext>(LeasingDbContext.Schema)
{
    protected override LeasingDbContext Create(DbContextOptions<LeasingDbContext> options) => new(options, new AccessScope());
}

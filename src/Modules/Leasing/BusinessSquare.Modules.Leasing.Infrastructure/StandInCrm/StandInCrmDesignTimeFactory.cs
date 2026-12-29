using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Leasing.Infrastructure.StandInCrm;

internal sealed class StandInCrmDesignTimeFactory() : DesignTimeFactory<StandInCrmDbContext>(StandInCrmDbContext.Schema)
{
    protected override StandInCrmDbContext Create(DbContextOptions<StandInCrmDbContext> options) => new(options);
}

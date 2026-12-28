using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Tenancy.Infrastructure.Persistence;

internal sealed class TenancyDesignTimeFactory() : DesignTimeFactory<TenancyDbContext>(TenancyDbContext.Schema)
{
    protected override TenancyDbContext Create(DbContextOptions<TenancyDbContext> options) => new(options, new AccessScope());
}

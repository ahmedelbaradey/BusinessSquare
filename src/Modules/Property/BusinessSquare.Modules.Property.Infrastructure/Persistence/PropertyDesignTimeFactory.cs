using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Properties.Infrastructure.Persistence;

internal sealed class PropertyDesignTimeFactory() : DesignTimeFactory<PropertyDbContext>(PropertyDbContext.Schema)
{
    protected override PropertyDbContext Create(DbContextOptions<PropertyDbContext> options) => new(options, new AccessScope());
}

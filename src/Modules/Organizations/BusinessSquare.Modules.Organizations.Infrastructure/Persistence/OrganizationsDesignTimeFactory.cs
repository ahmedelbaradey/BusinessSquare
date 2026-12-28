using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Organizations.Infrastructure.Persistence;

internal sealed class OrganizationsDesignTimeFactory() : DesignTimeFactory<OrganizationsDbContext>(OrganizationsDbContext.Schema)
{
    protected override OrganizationsDbContext Create(DbContextOptions<OrganizationsDbContext> options) => new(options, new AccessScope());
}

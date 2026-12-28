using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Persistence;

internal sealed class IdentityDesignTimeFactory() : DesignTimeFactory<IdentityModuleDbContext>(IdentityModuleDbContext.Schema)
{
    protected override IdentityModuleDbContext Create(DbContextOptions<IdentityModuleDbContext> options) => new(options);
}

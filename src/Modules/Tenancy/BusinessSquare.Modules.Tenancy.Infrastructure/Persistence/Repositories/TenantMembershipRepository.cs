using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Tenancy.Domain;

namespace BusinessSquare.Modules.Tenancy.Infrastructure.Persistence.Repositories;

internal sealed class TenantMembershipRepository(TenancyDbContext db) : Repository<TenancyDbContext, TenantMembership>(db);

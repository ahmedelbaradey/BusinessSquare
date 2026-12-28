using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Identity.Application;

namespace BusinessSquare.Modules.Identity.Infrastructure.Persistence;

internal sealed class IdentityUnitOfWork<TRequest, TResponse>(IdentityModuleDbContext db)
    : UnitOfWorkBehavior<TRequest, TResponse>(db, AssemblyReference.Assembly)
    where TRequest : ICommand<TResponse>;

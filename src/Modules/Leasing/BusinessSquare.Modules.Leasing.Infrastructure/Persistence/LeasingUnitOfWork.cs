using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Leasing.Application;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Persistence;

internal sealed class LeasingUnitOfWork<TRequest, TResponse>(LeasingDbContext db)
    : UnitOfWorkBehavior<TRequest, TResponse>(db, AssemblyReference.Assembly)
    where TRequest : ICommand<TResponse>;

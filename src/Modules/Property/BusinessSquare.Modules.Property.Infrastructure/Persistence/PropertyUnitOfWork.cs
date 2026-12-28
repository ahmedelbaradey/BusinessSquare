using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Properties.Application;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Properties.Infrastructure.Persistence;

internal sealed class PropertyUnitOfWork<TRequest, TResponse>(PropertyDbContext db)
    : UnitOfWorkBehavior<TRequest, TResponse>(db, AssemblyReference.Assembly)
    where TRequest : ICommand<TResponse>;

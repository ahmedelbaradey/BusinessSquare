using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Tenancy.Application;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Tenancy.Infrastructure.Persistence;

internal sealed class TenancyUnitOfWork<TRequest, TResponse>(TenancyDbContext db)
    : UnitOfWorkBehavior<TRequest, TResponse>(db, AssemblyReference.Assembly)
    where TRequest : ICommand<TResponse>;

using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Organizations.Application;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Organizations.Infrastructure.Persistence;

internal sealed class OrganizationsUnitOfWork<TRequest, TResponse>(OrganizationsDbContext db)
    : UnitOfWorkBehavior<TRequest, TResponse>(db, AssemblyReference.Assembly)
    where TRequest : ICommand<TResponse>;

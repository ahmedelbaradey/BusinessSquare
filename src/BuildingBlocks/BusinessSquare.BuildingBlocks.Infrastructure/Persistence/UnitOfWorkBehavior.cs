using System.Reflection;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BusinessSquare.BuildingBlocks.Infrastructure.Persistence;

/// <summary>
/// One transaction per command: the handler stages changes, this saves once and commits. Any exception rolls back.
/// Each module closes this over its own DbContext, and it only acts on that module's commands,
/// so a transaction never spans modules.
/// </summary>
public abstract class UnitOfWorkBehavior<TRequest, TResponse>(DbContext db, Assembly moduleAssembly)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICommand<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (typeof(TRequest).Assembly != moduleAssembly)
            return await next();

        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        try
        {
            var response = await next();
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return response;
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictException("common.concurrency_conflict");
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new ConflictException("common.duplicate");
        }
    }
}

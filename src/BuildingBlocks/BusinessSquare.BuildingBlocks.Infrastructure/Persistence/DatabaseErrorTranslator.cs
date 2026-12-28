using System.Net;
using BusinessSquare.BuildingBlocks.Application.Errors;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BusinessSquare.BuildingBlocks.Infrastructure.Persistence;

/// <summary>Failures reported by PostgreSQL. EF Core wraps them, so the cause is looked for inside.</summary>
public sealed class DatabaseErrorTranslator : IErrorTranslator
{
    public ErrorDescription? Translate(Exception exception)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            ErrorDescription? description = current switch
            {
                DbUpdateConcurrencyException => new(HttpStatusCode.Conflict, CommonErrorCodes.ConcurrencyConflict),
                PostgresException e => Describe(e.SqlState),
                NpgsqlException => Unavailable,
                _ => null
            };
            if (description is not null) return description;
        }
        return null;
    }

    private static ErrorDescription Unavailable => new(HttpStatusCode.ServiceUnavailable, CommonErrorCodes.ServiceUnavailable, NeedsAttention: true);

    private static ErrorDescription? Describe(string sqlState) => sqlState switch
    {
        PostgresErrorCodes.UniqueViolation => new(HttpStatusCode.Conflict, CommonErrorCodes.Duplicate),
        PostgresErrorCodes.ForeignKeyViolation => new(HttpStatusCode.Conflict, CommonErrorCodes.InUse),
        PostgresErrorCodes.DeadlockDetected or PostgresErrorCodes.SerializationFailure or PostgresErrorCodes.LockNotAvailable =>
            new(HttpStatusCode.Conflict, CommonErrorCodes.TryAgain),

        // Text PostgreSQL cannot store, such as a hidden null character.
        PostgresErrorCodes.CharacterNotInRepertoire or PostgresErrorCodes.UntranslatableCharacter =>
            new(HttpStatusCode.UnprocessableEntity, CommonErrorCodes.InvalidCharacters),

        // The domain should have refused these first, so someone has to look.
        PostgresErrorCodes.CheckViolation or PostgresErrorCodes.NotNullViolation
            or PostgresErrorCodes.StringDataRightTruncation or PostgresErrorCodes.NumericValueOutOfRange =>
            new(HttpStatusCode.UnprocessableEntity, CommonErrorCodes.InvalidData, NeedsAttention: true),

        PostgresErrorCodes.InvalidCatalogName => Unavailable,
        _ when IsOutage(sqlState) => Unavailable,
        _ => null
    };

    /// <summary>Connection failures (08), exhausted resources (53) and server shutdown or cancellation (57).</summary>
    private static bool IsOutage(string sqlState) => sqlState[..2] is "08" or "53" or "57";
}

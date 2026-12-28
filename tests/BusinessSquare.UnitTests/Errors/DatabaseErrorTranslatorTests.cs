using System.Net;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Xunit;

namespace BusinessSquare.UnitTests.Errors;

public class DatabaseErrorTranslatorTests
{
    private static readonly DatabaseErrorTranslator Translator = new();

    [Theory]
    [InlineData("23505", 409, CommonErrorCodes.Duplicate)]
    [InlineData("23503", 409, CommonErrorCodes.InUse)]
    [InlineData("40P01", 409, CommonErrorCodes.TryAgain)]
    [InlineData("40001", 409, CommonErrorCodes.TryAgain)]
    [InlineData("55P03", 409, CommonErrorCodes.TryAgain)]
    [InlineData("23514", 422, CommonErrorCodes.InvalidData)]
    [InlineData("22021", 422, CommonErrorCodes.InvalidCharacters)]
    [InlineData("22P05", 422, CommonErrorCodes.InvalidCharacters)]
    [InlineData("22001", 422, CommonErrorCodes.InvalidData)]
    [InlineData("57P01", 503, CommonErrorCodes.ServiceUnavailable)]
    [InlineData("53300", 503, CommonErrorCodes.ServiceUnavailable)]
    [InlineData("3D000", 503, CommonErrorCodes.ServiceUnavailable)]
    public void Database_errors_are_explained_even_when_wrapped(string sqlState, int status, string code)
    {
        var error = new PostgresException("message", "ERROR", "ERROR", sqlState);
        foreach (var failure in new Exception[] { error, new DbUpdateException("saving", error), new InvalidOperationException("transient", new DbUpdateException("saving", error)) })
            Assert.Equal((status, code), Translator.Translate(failure) is { } d ? ((int)d.Status, d.Code) : default);
    }

    [Fact]
    public void A_newer_version_is_a_conflict() =>
        Assert.Equal(CommonErrorCodes.ConcurrencyConflict, Translator.Translate(new DbUpdateConcurrencyException())!.Code);

    [Fact]
    public void A_lost_connection_is_an_outage()
    {
        var description = Translator.Translate(new InvalidOperationException("transient", new NpgsqlException("Failed to connect")))!;
        Assert.Equal((HttpStatusCode.ServiceUnavailable, true), (description.Status, description.NeedsAttention));
    }

    [Fact]
    public void A_mistake_in_our_sql_is_not_hidden_as_an_expected_error()
    {
        Assert.Null(Translator.Translate(new PostgresException("syntax error", "ERROR", "ERROR", "42601")));
        Assert.Null(Translator.Translate(new InvalidOperationException()));
    }
}

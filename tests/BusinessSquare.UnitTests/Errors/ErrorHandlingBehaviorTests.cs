using System.Globalization;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Application.Errors;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Commands.CreateUnit;
using BusinessSquare.Shared.Resources;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging.Abstractions;
using Npgsql;
using Xunit;

namespace BusinessSquare.UnitTests.Errors;

/// <summary>Whatever a handler throws, the application layer answers with a code and a message in the caller's language.</summary>
public class ErrorHandlingBehaviorTests
{
    private static readonly CreateUnitCommand Request = new(Guid.NewGuid(), "A-1", Samples.UnitDetails);

    public static TheoryData<Exception, int, string, string> Failures => new()
    {
        { new BusinessRuleException(UnitErrorCodes.NotMarketable), 422, "unit.not_marketable", "" },
        { new NotFoundException(UnitErrorCodes.NotFound), 404, "unit.not_found", "الوحدة غير موجودة." },
        { new ConflictException(CommonErrorCodes.Duplicate), 409, "common.duplicate", "" },
        { new ForbiddenException(CommonErrorCodes.Forbidden), 403, "common.forbidden", "" },
        { new ServiceUnavailableException(CommonErrorCodes.StorageUnavailable, new IOException()), 503, "common.storage_unavailable", "" },
        { new ValidationException([new ValidationFailure("Code", "x") { ErrorCode = "validation.required" }]), 422, "common.validation_failed", "" },
        { new DbUpdateConcurrencyException(), 409, "common.concurrency_conflict", "" },
        { new DbUpdateException("x", new PostgresException("x", "ERROR", "ERROR", "23505")), 409, "common.duplicate", "" },
        { new NpgsqlException("no connection"), 503, "common.service_unavailable", "" },
        { new OperationCanceledException(), 500, "common.server_error", "" }, // something inside gave up, not the caller
        { new NullReferenceException("secret detail"), 500, "common.server_error", "حدث خطأ ما. حاول مرة أخرى." }
    };

    [Theory, MemberData(nameof(Failures))]
    public async Task A_thrown_error_becomes_a_localized_answer(Exception thrown, int status, string code, string message)
    {
        var answer = await AskAsync(() => throw thrown);
        Assert.Equal((status, false, code), (answer.StatusCode, answer.Succeeded, answer.Code));
        Assert.Contains(answer.Message!, x => x is >= '\u0600' and <= '\u06ff');
        if (message != "") Assert.Equal(message, answer.Message);
        Assert.DoesNotContain("secret", answer.Message);
    }

    [Fact]
    public async Task A_returned_failure_gets_its_message_and_success_passes_untouched()
    {
        var failed = await AskAsync(() => Task.FromResult(Response.Failure<Guid>(System.Net.HttpStatusCode.Unauthorized, AuthErrorCodes.InvalidCredentials)));
        Assert.Equal((401, "auth.invalid_credentials", true), (failed.StatusCode, failed.Code, failed.Message?.Length > 0));

        var success = Response.Created(Guid.NewGuid());
        Assert.Same(success, await AskAsync(() => Task.FromResult(success)));
    }

    [Fact]
    public async Task A_caller_who_gave_up_gets_no_answer()
    {
        using var gone = new CancellationTokenSource();
        await gone.CancelAsync();
        await Assert.ThrowsAsync<OperationCanceledException>(() => AskAsync(() => throw new OperationCanceledException(), gone.Token));
    }

    private static async Task<BaseResponse<Guid>> AskAsync(MediatR.RequestHandlerDelegate<BaseResponse<Guid>> handler, CancellationToken ct = default)
    {
        await using var services = new ServiceCollection().AddLogging().AddLocalization().BuildServiceProvider();
        IErrorTranslator[] translators = [new ApplicationErrorTranslator(), new ValidationErrorTranslator(), new DatabaseErrorTranslator()];
        var errors = new ErrorDescriber(translators, services.GetRequiredService<IStringLocalizer<SharedResources>>(), NullLogger<ErrorDescriber>.Instance);
        CultureInfo.CurrentUICulture = new CultureInfo("ar-EG");
        return await new ErrorHandlingBehavior<CreateUnitCommand, BaseResponse<Guid>>(errors).Handle(Request, handler, ct);
    }
}

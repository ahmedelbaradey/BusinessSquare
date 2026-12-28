using BusinessSquare.BuildingBlocks.Application.Errors;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using Xunit;

namespace BusinessSquare.UnitTests.Errors;

public class ApplicationErrorTranslatorTests
{
    public static TheoryData<Exception, int> Failures => new()
    {
        { new BusinessRuleException(UnitErrorCodes.InUse), 422 },
        { new NotFoundException(UnitErrorCodes.InUse), 404 },
        { new ConflictException(UnitErrorCodes.InUse), 409 },
        { new ForbiddenException(UnitErrorCodes.InUse), 403 },
        { new ServiceUnavailableException(UnitErrorCodes.InUse), 503 }
    };

    [Theory, MemberData(nameof(Failures))]
    public void Each_kind_of_failure_has_its_status(Exception failure, int status)
    {
        var description = new ApplicationErrorTranslator().Translate(failure)!;
        Assert.Equal((status, UnitErrorCodes.InUse), ((int)description.Status, description.Code));
        Assert.Equal(status == 503, description.NeedsAttention);
    }

    [Fact]
    public void Message_values_are_passed_on() =>
        Assert.Equal([30], new ApplicationErrorTranslator().Translate(new BusinessRuleException(UnitErrorCodes.TooManyFiles, 30))!.Args);

    [Fact]
    public void Anything_else_is_left_to_the_others() => Assert.Null(new ApplicationErrorTranslator().Translate(new InvalidOperationException()));
}

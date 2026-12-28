using System.Net;
using BusinessSquare.Api.Errors;
using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using Xunit;

namespace BusinessSquare.UnitTests.Errors;

public class FailedResponseTranslatorTests
{
    [Fact]
    public void A_returned_failure_keeps_its_status_and_code()
    {
        var description = new FailedResponseTranslator().Translate(new FailedResponseException(401, AuthErrorCodes.InvalidCredentials))!;
        Assert.Equal((HttpStatusCode.Unauthorized, AuthErrorCodes.InvalidCredentials), (description.Status, description.Code));
    }
}

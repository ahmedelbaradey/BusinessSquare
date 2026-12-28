using BusinessSquare.Api.Errors;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace BusinessSquare.UnitTests.Errors;

public class RequestErrorTranslatorTests
{
    [Theory]
    [InlineData(413, 413, CommonErrorCodes.RequestTooLarge)]
    [InlineData(400, 400, CommonErrorCodes.InvalidRequest)]
    [InlineData(408, 400, CommonErrorCodes.InvalidRequest)]
    public void Unreadable_requests_are_explained(int thrown, int answered, string code)
    {
        var description = new RequestErrorTranslator().Translate(new BadHttpRequestException("x", thrown))!;
        Assert.Equal((answered, code), ((int)description.Status, description.Code));
    }
}

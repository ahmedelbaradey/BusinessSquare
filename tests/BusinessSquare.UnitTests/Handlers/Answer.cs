using BusinessSquare.BuildingBlocks.Application;
using Xunit;

namespace BusinessSquare.UnitTests.Handlers;

/// <summary>The two answers most commands give.</summary>
internal static class Answer
{
    public static void IsCreated(Guid id, BaseResponse<Guid> response) => Assert.Equal((201, true, id), (response.StatusCode, response.Succeeded, response.Data));

    public static void IsDone(BaseResponse<bool> response) => Assert.Equal((200, true, true), (response.StatusCode, response.Succeeded, response.Data));
}

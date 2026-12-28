namespace BusinessSquare.BuildingBlocks.Application;

/// <summary>An answer that can also say that the request failed.</summary>
public interface IResponse<out TSelf> where TSelf : IResponse<TSelf>
{
    bool Succeeded { get; }
    int StatusCode { get; }
    string? Code { get; }

    static abstract TSelf From(BaseResponse<object> failure);
}

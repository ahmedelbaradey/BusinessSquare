using System.Net;

namespace BusinessSquare.BuildingBlocks.Application;

/// <summary>The envelope returned by every API endpoint, for success and failure alike.</summary>
public sealed record BaseResponse<T> : IResponse<BaseResponse<T>>
{
    public required int StatusCode { get; init; }
    public required bool Succeeded { get; init; }

    /// <summary>Stable error identifier; null on success.</summary>
    public string? Code { get; init; }

    /// <summary>Message localized to the request culture.</summary>
    public string? Message { get; init; }
    public T? Data { get; init; }
    public IReadOnlyList<FieldError> Errors { get; init; } = [];

    public static BaseResponse<T> From(BaseResponse<object> failure) =>
        Response.Failure<T>((HttpStatusCode)failure.StatusCode, failure.Code!, failure.Message, failure.Errors);
}

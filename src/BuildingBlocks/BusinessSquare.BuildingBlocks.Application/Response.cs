using System.Net;

namespace BusinessSquare.BuildingBlocks.Application;

public static class Response
{
    public static BaseResponse<T> Success<T>(T data) =>
        new() { StatusCode = (int)HttpStatusCode.OK, Succeeded = true, Data = data };

    public static BaseResponse<T> Created<T>(T data) =>
        new() { StatusCode = (int)HttpStatusCode.Created, Succeeded = true, Data = data };

    public static BaseResponse<T> Failure<T>(HttpStatusCode status, string code, string? message = null, IReadOnlyList<FieldError>? errors = null) =>
        new() { StatusCode = (int)status, Succeeded = false, Code = code, Message = message, Errors = errors ?? [] };
}

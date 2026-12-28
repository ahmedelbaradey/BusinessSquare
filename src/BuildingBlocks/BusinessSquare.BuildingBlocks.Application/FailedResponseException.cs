namespace BusinessSquare.BuildingBlocks.Application;

/// <summary>
/// Raised by the controller base when a handler returned a failure instead of throwing, i.e. after its work was committed.
/// The error middleware then localizes it like any other error.
/// </summary>
public sealed class FailedResponseException(int statusCode, string code) : Exception(code)
{
    public int StatusCode { get; } = statusCode;
    public string Code { get; } = code;
}

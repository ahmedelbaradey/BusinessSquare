namespace BusinessSquare.BuildingBlocks.Domain;

/// <summary>Something the API depends on is not working. The same request may succeed later.</summary>
public sealed class ServiceUnavailableException(string code, Exception? cause = null) : AppException(code)
{
    public Exception? Cause { get; } = cause;
}

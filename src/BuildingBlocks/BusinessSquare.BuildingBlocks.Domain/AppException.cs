namespace BusinessSquare.BuildingBlocks.Domain;

/// <summary>
/// An expected failure. <see cref="Code"/> is a stable, client-facing identifier and the key of the localized message.
/// </summary>
public abstract class AppException(string code, params object[] args) : Exception(code)
{
    public string Code { get; } = code;
    public object[] Args { get; } = args;
}

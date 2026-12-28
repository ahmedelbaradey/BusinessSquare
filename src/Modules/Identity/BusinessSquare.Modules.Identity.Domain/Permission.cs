namespace BusinessSquare.Modules.Identity.Domain;

/// <summary>Persisted copy of the permission catalogue. Roles hold permissions as role claims.</summary>
public sealed class Permission
{
    public required string Code { get; init; }
    public required string Module { get; init; }
}

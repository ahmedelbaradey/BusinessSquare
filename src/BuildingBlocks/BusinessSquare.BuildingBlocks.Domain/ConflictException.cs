namespace BusinessSquare.BuildingBlocks.Domain;

/// <summary>The write collides with existing data or with a newer version of the record.</summary>
public sealed class ConflictException(string code, params object[] args) : AppException(code, args);

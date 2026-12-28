namespace BusinessSquare.BuildingBlocks.Domain;

/// <summary>The record does not exist, or the caller may not know that it does.</summary>
public sealed class NotFoundException(string code) : AppException(code);

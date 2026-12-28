namespace BusinessSquare.BuildingBlocks.Domain;

public sealed class ForbiddenException(string code) : AppException(code);

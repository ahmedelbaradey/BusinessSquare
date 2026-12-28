namespace BusinessSquare.BuildingBlocks.Domain;

/// <summary>A business rule or state transition was violated.</summary>
public sealed class BusinessRuleException(string code, params object[] args) : AppException(code, args);

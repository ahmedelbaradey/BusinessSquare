namespace BusinessSquare.BuildingBlocks.Application;

/// <summary>What is wrong with one field: a stable code for programs and a message in the user's language.</summary>
public sealed record FieldError(string Field, string Code, string Message);

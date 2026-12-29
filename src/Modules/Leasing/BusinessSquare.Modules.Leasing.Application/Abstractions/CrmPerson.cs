namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

/// <param name="Phone">Normalized, or null when the CRM has none.</param>
public sealed record CrmPerson(string Name, string? Phone, string? Email, string? Company);

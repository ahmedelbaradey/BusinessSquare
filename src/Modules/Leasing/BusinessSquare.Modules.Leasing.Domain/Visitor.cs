namespace BusinessSquare.Modules.Leasing.Domain;

/// <param name="Phone">As returned by <see cref="PhoneNumber.TryNormalize"/>.</param>
public sealed record Visitor(string Name, string Phone, string? Email, string? Company);

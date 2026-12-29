namespace BusinessSquare.Modules.Leasing.Domain;

public sealed record ViewingWishes(ContactMethod ContactBy, int? TeamSize, DateOnly? MoveInDate, string? Notes);

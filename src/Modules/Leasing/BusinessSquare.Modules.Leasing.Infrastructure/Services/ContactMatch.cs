namespace BusinessSquare.Modules.Leasing.Infrastructure.Services;

/// <summary>The contact a request belongs to, or the two that both claim it.</summary>
internal sealed record ContactMatch(string? ContactId, string? PhoneContactId = null, string? EmailContactId = null);

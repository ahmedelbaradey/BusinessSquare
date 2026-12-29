namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

/// <summary>One of the two contacts the request could belong to.</summary>
public sealed record LeadContactDto(string Id, string Name, string? Phone, string? Email, string? Company);

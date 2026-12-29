using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

/// <summary>One request exactly as the visitor sent it.</summary>
public sealed record CrmRequest(string Reference, DateTimeOffset SentAt, Visitor Visitor, ViewingWishes Wishes, LeadOrigin Origin);

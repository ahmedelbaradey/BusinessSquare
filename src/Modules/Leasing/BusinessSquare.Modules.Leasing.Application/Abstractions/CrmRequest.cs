using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

/// <summary>One request exactly as the visitor sent it.</summary>
/// <param name="Space">Null when it is about a unit.</param>
public sealed record CrmRequest(string Reference, DateTimeOffset SentAt, Visitor Visitor, ViewingWishes Wishes, SpaceWishes? Space, LeadOrigin Origin);

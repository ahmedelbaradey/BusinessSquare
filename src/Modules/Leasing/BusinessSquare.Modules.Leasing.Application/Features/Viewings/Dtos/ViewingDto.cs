using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Dtos;

/// <summary>A viewing with what the person who shows the unit needs to know about the visitor.</summary>
public sealed record ViewingDto(
    Guid Id, DateTimeOffset StartsAt, ViewingStatus Status, ViewingOutcome? Outcome, Guid EmployeeId, string? EmployeeName,
    Guid LeadId, string Reference, string VisitorName, string Phone, string? Email, string? Company, string? Notes,
    Guid UnitId, string UnitCode, Guid PropertyId, LocalizedName? Property, uint Version);

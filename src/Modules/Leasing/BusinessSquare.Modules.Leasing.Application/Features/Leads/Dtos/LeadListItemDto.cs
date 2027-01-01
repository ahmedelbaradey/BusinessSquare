using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

public sealed record LeadListItemDto(
    Guid Id, string Reference, string Name, string? Company, string? UnitCode, Guid? PropertyId, LocalizedName? Property, string? City, decimal? AreaSqm, LeadSource Source, string? Campaign,
    Guid? EmployeeId, string? EmployeeName, Guid? ProposedEmployeeId, string? ProposedEmployeeName,
    DeliveryStatus Delivery, DeliveryProblem? DeliveryProblem, DateTimeOffset CreatedAt);

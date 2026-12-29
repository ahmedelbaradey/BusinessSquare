using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Shared.Contracts;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

public sealed record LeadDto(
    Guid Id, string Reference, string Name, string Phone, string? Email, string? Company,
    Guid UnitId, string UnitCode, Guid PropertyId, LocalizedName? Property, ContactMethod ContactBy, int? TeamSize, DateOnly? MoveInDate, string? Notes,
    LeadSource Source, string Language, string? Page, string? UtmSource, string? UtmMedium, string? UtmCampaign,
    Guid? EmployeeId, string? EmployeeName, Guid? ProposedEmployeeId, string? ProposedEmployeeName,
    DeliveryStatus Delivery, DeliveryProblem? DeliveryProblem, DateTimeOffset? NextTryAt, DateTimeOffset CreatedAt, uint Version);

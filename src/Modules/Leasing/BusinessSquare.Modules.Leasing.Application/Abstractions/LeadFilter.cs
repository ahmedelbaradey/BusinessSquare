using BusinessSquare.Modules.Leasing.Domain;

namespace BusinessSquare.Modules.Leasing.Application.Abstractions;

/// <param name="Assigned">False also leaves out requests with an employee the CRM has yet to confirm.</param>
public sealed record LeadFilter(Guid? EmployeeId = null, bool? Assigned = null, DeliveryStatus? Delivery = null);

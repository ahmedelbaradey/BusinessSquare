using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeadEmployees;

public sealed record ListLeadEmployeesQuery(Guid LeadId) : IQuery<BaseResponse<IReadOnlyList<LeadEmployeeDto>>>;

using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListViewingEmployees;

public sealed record ListViewingEmployeesQuery(Guid LeadId) : IQuery<BaseResponse<IReadOnlyList<LeadEmployeeDto>>>;

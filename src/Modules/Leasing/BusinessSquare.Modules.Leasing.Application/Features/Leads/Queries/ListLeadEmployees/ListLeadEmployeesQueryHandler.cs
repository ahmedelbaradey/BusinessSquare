using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeadEmployees;

internal sealed class ListLeadEmployeesQueryHandler(ILeadAssigner assigner) : IQueryHandler<ListLeadEmployeesQuery, BaseResponse<IReadOnlyList<LeadEmployeeDto>>>
{
    public async Task<BaseResponse<IReadOnlyList<LeadEmployeeDto>>> Handle(ListLeadEmployeesQuery request, CancellationToken ct) =>
        Response.Success(await assigner.ListEmployeesAsync(request.LeadId, ct));
}

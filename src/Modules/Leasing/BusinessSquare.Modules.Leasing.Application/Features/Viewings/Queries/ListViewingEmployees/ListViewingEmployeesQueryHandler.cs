using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListViewingEmployees;

internal sealed class ListViewingEmployeesQueryHandler(IViewingEmployees employees) : IQueryHandler<ListViewingEmployeesQuery, BaseResponse<IReadOnlyList<LeadEmployeeDto>>>
{
    public async Task<BaseResponse<IReadOnlyList<LeadEmployeeDto>>> Handle(ListViewingEmployeesQuery request, CancellationToken ct) =>
        Response.Success(await employees.ListAsync(request.LeadId, ct));
}

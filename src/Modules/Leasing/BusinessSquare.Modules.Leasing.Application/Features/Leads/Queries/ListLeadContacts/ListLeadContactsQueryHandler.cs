using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Leasing.Application.Abstractions;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Dtos;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeadContacts;

internal sealed class ListLeadContactsQueryHandler(ILeadContactChooser contacts) : IQueryHandler<ListLeadContactsQuery, BaseResponse<IReadOnlyList<LeadContactDto>>>
{
    public async Task<BaseResponse<IReadOnlyList<LeadContactDto>>> Handle(ListLeadContactsQuery request, CancellationToken ct)
    {
        var options = await contacts.ListAsync(request.LeadId, ct);
        return Response.Success<IReadOnlyList<LeadContactDto>>(
            [.. options.Select(x => new LeadContactDto(x.Id, x.Person.Name, x.Person.Phone, x.Person.Email, x.Person.Company))]);
    }
}

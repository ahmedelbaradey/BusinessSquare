using BusinessSquare.BuildingBlocks.Application;
using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListMyLeads;

internal sealed class ListMyLeadsQueryValidator : AbstractValidator<ListMyLeadsQuery>
{
    public ListMyLeadsQueryValidator()
    {
        Include(new PagedQueryValidator());
    }
}

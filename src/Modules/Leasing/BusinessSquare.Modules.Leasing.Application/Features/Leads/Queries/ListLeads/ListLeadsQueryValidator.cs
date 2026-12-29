using BusinessSquare.BuildingBlocks.Application;
using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeads;

internal sealed class ListLeadsQueryValidator : AbstractValidator<ListLeadsQuery>
{
    public ListLeadsQueryValidator()
    {
        Include(new PagedQueryValidator());
        RuleFor(x => x.Delivery).IsInEnum();
    }
}

using BusinessSquare.BuildingBlocks.Application;
using FluentValidation;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Queries.SearchAgreements;

internal sealed class SearchAgreementsQueryValidator : AbstractValidator<SearchAgreementsQuery>
{
    public SearchAgreementsQueryValidator()
    {
        Include(new PagedQueryValidator());
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Status).IsInEnum();
    }
}

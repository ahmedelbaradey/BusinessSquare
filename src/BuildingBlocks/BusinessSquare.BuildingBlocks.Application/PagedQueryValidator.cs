using FluentValidation;

namespace BusinessSquare.BuildingBlocks.Application;

/// <summary>Include in the validator of every paged query, so page size can never be unbounded.</summary>
public sealed class PagedQueryValidator : AbstractValidator<IPagedQuery>
{
    public const int MaxPageSize = 100;

    public PagedQueryValidator()
    {
        RuleFor(x => x.Page).InclusiveBetween(1, 1_000_000);
        RuleFor(x => x.PageSize).InclusiveBetween(1, MaxPageSize);
        RuleFor(x => x.Search).MaximumLength(100);
    }
}

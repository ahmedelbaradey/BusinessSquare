using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Application.Features.Viewings.Common;
using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.Viewings.Queries.ListMyViewings;

internal sealed class ListMyViewingsQueryValidator : AbstractValidator<ListMyViewingsQuery>
{
    public ListMyViewingsQueryValidator()
    {
        RuleFor(x => x.From).NotEmpty();
        RuleFor(x => x.To).NotEmpty().LessThan(DateOnly.MaxValue).GreaterThanOrEqualTo(x => x.From).WithErrorCode(ValidationErrorCodes.EndsBeforeStart)
            .Must((x, to) => to.DayNumber - x.From.DayNumber < ViewingPeriod.MaxDays).WithErrorCode(ValidationErrorCodes.PeriodTooLong);
    }
}

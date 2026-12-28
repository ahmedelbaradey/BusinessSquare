using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using FluentValidation;

namespace BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.AssignOwnership;

internal sealed class AssignOwnershipCommandValidator : AbstractValidator<AssignOwnershipCommand>
{
    public AssignOwnershipCommandValidator()
    {
        RuleFor(x => x.OwnerId).NotEmpty();
        RuleFor(x => x.SharePercentage).GreaterThan(0).LessThanOrEqualTo(100).PrecisionScale(7, 4, true);
        RuleFor(x => x.EffectiveFrom).NotEmpty();
        RuleFor(x => x.EffectiveTo).GreaterThanOrEqualTo(x => x.EffectiveFrom).WithErrorCode(ValidationErrorCodes.EndsBeforeStart);
    }
}

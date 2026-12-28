using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using FluentValidation;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.DraftAgreement;

internal sealed class DraftAgreementCommandValidator : AbstractValidator<DraftAgreementCommand>
{
    public DraftAgreementCommandValidator()
    {
        RuleFor(x => x.OwnerId).NotEmpty();
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.ReferenceNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate).WithErrorCode(ValidationErrorCodes.EndsBeforeStart);
    }
}

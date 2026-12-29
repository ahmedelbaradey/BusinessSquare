using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Ownership.Domain;
using FluentValidation;

namespace BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.DraftAgreement;

internal sealed class DraftAgreementCommandValidator : AbstractValidator<DraftAgreementCommand>
{
    public DraftAgreementCommandValidator()
    {
        RuleFor(x => x.OwnerId).NotEmpty();
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Coverage).IsInEnum();
        RuleFor(x => x.PlaceId.GetValueOrDefault()).NotEmpty().OverridePropertyName(x => x.PlaceId).When(x => x.Coverage != AgreementCoverage.Property);
        RuleFor(x => x.PlaceId).Null().When(x => x.Coverage == AgreementCoverage.Property).WithErrorCode(ValidationErrorCodes.InvalidValue);
        RuleFor(x => x.ReferenceNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.EndDate).GreaterThanOrEqualTo(x => x.StartDate).WithErrorCode(ValidationErrorCodes.EndsBeforeStart);
    }
}

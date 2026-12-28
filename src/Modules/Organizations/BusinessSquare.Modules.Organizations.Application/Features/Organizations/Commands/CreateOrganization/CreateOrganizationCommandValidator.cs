using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using FluentValidation;

namespace BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.CreateOrganization;

internal sealed class CreateOrganizationCommandValidator : AbstractValidator<CreateOrganizationCommand>
{
    public CreateOrganizationCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30).Matches("^[A-Za-z0-9-]+$").WithErrorCode(ValidationErrorCodes.CodeFormat);
        RuleFor(x => x.NameAr).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NameEn).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CommercialRegistrationNumber).MaximumLength(50);
        RuleFor(x => x.TaxNumber).MaximumLength(50);
    }
}

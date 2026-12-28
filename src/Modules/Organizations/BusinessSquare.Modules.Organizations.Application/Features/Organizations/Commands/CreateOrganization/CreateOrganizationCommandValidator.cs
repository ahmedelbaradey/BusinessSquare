using BusinessSquare.BuildingBlocks.Application.Validation;
using FluentValidation;

namespace BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.CreateOrganization;

internal sealed class CreateOrganizationCommandValidator : AbstractValidator<CreateOrganizationCommand>
{
    public CreateOrganizationCommandValidator()
    {
        RuleFor(x => x.Code).IsRecordCode();
        RuleFor(x => x.NameAr).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NameEn).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CommercialRegistrationNumber).MaximumLength(50);
        RuleFor(x => x.TaxNumber).MaximumLength(50);
    }
}

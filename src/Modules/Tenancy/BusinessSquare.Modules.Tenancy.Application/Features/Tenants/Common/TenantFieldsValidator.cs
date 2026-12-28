using FluentValidation;

namespace BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Common;

internal sealed class TenantFieldsValidator : AbstractValidator<ITenantFields>
{
    public TenantFieldsValidator()
    {
        RuleFor(x => x.NameAr).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NameEn).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CommercialRegistrationNumber).MaximumLength(50);
        RuleFor(x => x.TaxNumber).MaximumLength(50);
        RuleFor(x => x.ContactEmail).EmailAddress().MaximumLength(256).When(x => !string.IsNullOrEmpty(x.ContactEmail));
        RuleFor(x => x.ContactPhone).MaximumLength(30);
    }
}

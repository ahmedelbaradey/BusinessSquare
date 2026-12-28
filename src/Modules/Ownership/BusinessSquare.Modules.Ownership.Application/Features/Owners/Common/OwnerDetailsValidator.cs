using BusinessSquare.Modules.Ownership.Domain;
using FluentValidation;

namespace BusinessSquare.Modules.Ownership.Application.Features.Owners.Common;

internal sealed class OwnerDetailsValidator : AbstractValidator<OwnerDetails>
{
    public OwnerDetailsValidator()
    {
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.NameAr).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NameEn).NotEmpty().MaximumLength(200);
        RuleFor(x => x.IdentificationNumber).MaximumLength(50);
        RuleFor(x => x.Email).EmailAddress().MaximumLength(256).When(x => !string.IsNullOrEmpty(x.Email));
        RuleFor(x => x.Phone).MaximumLength(30);
    }
}

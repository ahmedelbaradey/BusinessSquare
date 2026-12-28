using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Properties.Domain;
using FluentValidation;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Common;

internal sealed class PropertyDetailsValidator : AbstractValidator<PropertyDetails>
{
    public PropertyDetailsValidator()
    {
        RuleFor(x => x.NameAr).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NameEn).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DescriptionAr).MaximumLength(4000);
        RuleFor(x => x.DescriptionEn).MaximumLength(4000);
        RuleFor(x => x.Governorate).NotEmpty().MaximumLength(100);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.AddressAr).NotEmpty().MaximumLength(500);
        RuleFor(x => x.AddressEn).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
        RuleFor(x => x.Longitude).NotNull().WithErrorCode(ValidationErrorCodes.BothCoordinates).When(x => x.Latitude is not null);
        RuleFor(x => x.Latitude).NotNull().WithErrorCode(ValidationErrorCodes.BothCoordinates).When(x => x.Longitude is not null);
    }
}

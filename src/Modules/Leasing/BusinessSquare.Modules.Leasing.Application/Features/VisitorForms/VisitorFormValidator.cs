using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.VisitorForms;

/// <summary>Only the name and the phone number are required (R04).</summary>
internal sealed class VisitorFormValidator : AbstractValidator<IVisitorForm>
{
    public VisitorFormValidator()
    {
        RuleFor(x => x.SubmissionId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(40).IsPhoneNumber();
        RuleFor(x => x.Company).MaximumLength(200);
        RuleFor(x => x.TeamSize).InclusiveBetween(1, 10_000);
        RuleFor(x => x.Language).NotEmpty().Must(x => x is "ar" or "en").WithErrorCode(ValidationErrorCodes.UnsupportedLanguage);
        RuleFor(x => x.Page).MaximumLength(500);
        RuleFor(x => x.UtmSource).MaximumLength(200);
        RuleFor(x => x.UtmMedium).MaximumLength(200);
        RuleFor(x => x.UtmCampaign).MaximumLength(200);
    }
}

using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Leasing.Application.Features.ViewingRequests.Common;
using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.ViewingRequests.Commands.RequestViewing;

internal sealed class RequestViewingCommandValidator : AbstractValidator<RequestViewingCommand>
{
    public RequestViewingCommandValidator()
    {
        RuleFor(x => x.SubmissionId).NotEmpty();
        RuleFor(x => x.UnitId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(40).IsPhoneNumber();
        RuleFor(x => x.Email).MaximumLength(256).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.Company).MaximumLength(200);
        RuleFor(x => x.ContactBy).IsInEnum();
        RuleFor(x => x.TeamSize).InclusiveBetween(1, 10_000);
        RuleFor(x => x.Notes).MaximumLength(2000);
        RuleFor(x => x.Language).NotEmpty().Must(x => x is "ar" or "en").WithErrorCode(ValidationErrorCodes.UnsupportedLanguage);
        RuleFor(x => x.Page).MaximumLength(500);
        RuleFor(x => x.UtmSource).MaximumLength(200);
        RuleFor(x => x.UtmMedium).MaximumLength(200);
        RuleFor(x => x.UtmCampaign).MaximumLength(200);
    }
}

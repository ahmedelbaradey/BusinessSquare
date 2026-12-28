using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using FluentValidation;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.UpdateUser;

internal sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.PhoneNumber).MaximumLength(30);
        RuleFor(x => x.PreferredLanguage).Must(x => x is "ar" or "en").WithErrorCode(ValidationErrorCodes.UnsupportedLanguage);
    }
}

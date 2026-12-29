using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;
using BusinessSquare.Modules.Identity.Application.Common;
using FluentValidation;

namespace BusinessSquare.Modules.Identity.Application.Features.Users.Commands.CreateUser;

internal sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.PhoneNumber).MaximumLength(30);
        RuleFor(x => x.PreferredLanguage).Must(x => x is "ar" or "en").WithErrorCode(ValidationErrorCodes.UnsupportedLanguage);
        RuleFor(x => x.Password).NotEmpty().MaximumLength(200);
        Include(new RoleSelectionValidator());
    }
}

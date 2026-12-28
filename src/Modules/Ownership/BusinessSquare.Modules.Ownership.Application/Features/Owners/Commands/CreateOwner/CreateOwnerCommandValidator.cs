using BusinessSquare.Modules.Ownership.Application.Features.Owners.Common;
using FluentValidation;

namespace BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.CreateOwner;

internal sealed class CreateOwnerCommandValidator : AbstractValidator<CreateOwnerCommand>
{
    public CreateOwnerCommandValidator()
    {
        RuleFor(x => x.OrganizationId).NotEmpty();
        RuleFor(x => x.Details).NotNull().SetValidator(new OwnerDetailsValidator());
    }
}

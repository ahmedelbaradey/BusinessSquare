using BusinessSquare.Modules.Properties.Application.Features.Properties.Common;
using FluentValidation;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.UpdateProperty;

internal sealed class UpdatePropertyCommandValidator : AbstractValidator<UpdatePropertyCommand>
{
    public UpdatePropertyCommandValidator() => RuleFor(x => x.Details).NotNull().SetValidator(new PropertyDetailsValidator());
}

using BusinessSquare.BuildingBlocks.Application.Validation;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Common;
using BusinessSquare.Modules.Properties.Domain;
using FluentValidation;

namespace BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.CreateProperty;

internal sealed class CreatePropertyCommandValidator : AbstractValidator<CreatePropertyCommand>
{
    public CreatePropertyCommandValidator()
    {
        RuleFor(x => x.OperatorOrganizationId).NotEmpty();
        RuleFor(x => x.Code).IsRecordCode();
        RuleFor(x => x.OperatingModel).IsInEnum();
        RuleFor(x => x.Details).NotNull().SetValidator(new PropertyDetailsValidator());
    }
}

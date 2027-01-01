using BusinessSquare.Modules.Leasing.Application.Features.VisitorForms;
using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.SpaceRequests.Commands.RequestSpace;

internal sealed class RequestSpaceCommandValidator : AbstractValidator<RequestSpaceCommand>
{
    public RequestSpaceCommandValidator()
    {
        Include(new VisitorFormValidator());
        RuleFor(x => x.AreaSqm).GreaterThan(0).LessThan(1_000_000).PrecisionScale(10, 2, true);
        RuleFor(x => x.City).MaximumLength(100);
        RuleFor(x => x.DeliveryLevel).IsInEnum();
    }
}

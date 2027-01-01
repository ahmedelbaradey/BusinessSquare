using BusinessSquare.Modules.Leasing.Application.Features.VisitorForms;
using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.ViewingRequests.Commands.RequestViewing;

internal sealed class RequestViewingCommandValidator : AbstractValidator<RequestViewingCommand>
{
    public RequestViewingCommandValidator()
    {
        Include(new VisitorFormValidator());
        RuleFor(x => x.UnitId).NotEmpty();
        RuleFor(x => x.Email).MaximumLength(256).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x.ContactBy).IsInEnum();
        RuleFor(x => x.Notes).MaximumLength(2000);
    }
}

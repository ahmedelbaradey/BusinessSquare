using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.ChooseLeadContact;

internal sealed class ChooseLeadContactCommandValidator : AbstractValidator<ChooseLeadContactCommand>
{
    public ChooseLeadContactCommandValidator()
    {
        RuleFor(x => x.ContactId).NotEmpty().MaximumLength(100);
    }
}

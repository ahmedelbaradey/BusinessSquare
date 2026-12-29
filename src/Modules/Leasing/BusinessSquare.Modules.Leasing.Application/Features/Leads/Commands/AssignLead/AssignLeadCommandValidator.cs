using FluentValidation;

namespace BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.AssignLead;

internal sealed class AssignLeadCommandValidator : AbstractValidator<AssignLeadCommand>
{
    public AssignLeadCommandValidator()
    {
        RuleFor(x => x.EmployeeId).NotEmpty();
    }
}

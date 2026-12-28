using FluentValidation;

namespace BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.AddTenantMember;

internal sealed class AddTenantMemberCommandValidator : AbstractValidator<AddTenantMemberCommand>
{
    public AddTenantMemberCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Role).IsInEnum();
    }
}

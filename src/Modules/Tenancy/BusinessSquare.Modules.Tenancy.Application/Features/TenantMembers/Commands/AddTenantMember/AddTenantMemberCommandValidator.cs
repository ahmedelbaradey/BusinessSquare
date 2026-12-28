using FluentValidation;

namespace BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.AddTenantMember;

internal sealed class AddTenantMemberCommandValidator : AbstractValidator<AddTenantMemberCommand>
{
    public AddTenantMemberCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Role).IsInEnum();
    }
}

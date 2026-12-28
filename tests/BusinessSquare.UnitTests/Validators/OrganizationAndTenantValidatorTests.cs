using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.CreateOrganization;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Commands.UpdateOrganization;
using BusinessSquare.Modules.Tenancy.Application.Features.TenantMembers.Commands.AddTenantMember;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.CreateTenant;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Commands.UpdateTenant;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Common;
using BusinessSquare.Modules.Tenancy.Domain;
using Xunit;

namespace BusinessSquare.UnitTests.Validators;

public class OrganizationAndTenantValidatorTests
{
    private static readonly CreateTenantCommand NewTenant = new(Guid.NewGuid(), "دلتا", "Delta", null, null, "info@example.com", null);

    [Fact]
    public void CreateOrganizationCommandValidator_checks_the_code_and_names()
    {
        var valid = new CreateOrganizationCommand("BS-1", "شركة", "Company", null, null, null);
        Check.Accepts(new CreateOrganizationCommandValidator(), valid);
        Check.Refuses(new CreateOrganizationCommandValidator(), valid with { Code = "has space", NameAr = "", NameEn = "" }, "Code", "NameAr", "NameEn");
    }

    [Fact]
    public void UpdateOrganizationCommandValidator_checks_the_names()
    {
        var valid = new UpdateOrganizationCommand(Guid.NewGuid(), "شركة", "Company", null, null, true, 1);
        Check.Accepts(new UpdateOrganizationCommandValidator(), valid);
        Check.Refuses(new UpdateOrganizationCommandValidator(), valid with { NameAr = "", TaxNumber = Samples.TooLong }, "NameAr", "TaxNumber");
    }

    [Fact]
    public void TenantFieldsValidator_checks_names_and_contacts()
    {
        Check.Accepts(new TenantFieldsValidator(), NewTenant with { ContactEmail = "" });
        Check.Refuses(new TenantFieldsValidator(), NewTenant with { NameEn = "", ContactEmail = "nope", ContactPhone = Samples.TooLong }, "NameEn", "ContactEmail", "ContactPhone");
    }

    [Fact]
    public void CreateTenantCommandValidator_also_needs_an_organization()
    {
        Check.Accepts(new CreateTenantCommandValidator(), NewTenant);
        Check.Refuses(new CreateTenantCommandValidator(), NewTenant with { ServicingOrganizationId = Guid.Empty, NameAr = "" }, "ServicingOrganizationId", "NameAr");
    }

    [Fact]
    public void UpdateTenantCommandValidator_also_knows_the_statuses()
    {
        var valid = new UpdateTenantCommand(Guid.NewGuid(), "دلتا", "Delta", null, null, null, null, TenantStatus.Active, 1);
        Check.Accepts(new UpdateTenantCommandValidator(), valid);
        Check.Refuses(new UpdateTenantCommandValidator(), valid with { NameAr = "", Status = (TenantStatus)99 }, "NameAr", "Status");
    }

    [Fact]
    public void AddTenantMemberCommandValidator_needs_an_email_and_a_known_role()
    {
        Check.Accepts(new AddTenantMemberCommandValidator(), new AddTenantMemberCommand(Guid.NewGuid(), "sara@example.com", TenantMemberRole.Employee));
        Check.Refuses(new AddTenantMemberCommandValidator(), new AddTenantMemberCommand(Guid.NewGuid(), "sara", (TenantMemberRole)99), "Email", "Role");
    }
}

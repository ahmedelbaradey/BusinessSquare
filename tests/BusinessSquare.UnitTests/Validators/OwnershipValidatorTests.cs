using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.ChangeAgreementStatus;
using BusinessSquare.Modules.Ownership.Application.Features.Agreements.Commands.DraftAgreement;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.CreateOwner;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Commands.UpdateOwner;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Common;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.AssignOwnership;
using BusinessSquare.Modules.Ownership.Application.Features.PropertyOwnerships.Commands.EndOwnership;
using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Modules.Properties.Domain;
using Xunit;

namespace BusinessSquare.UnitTests.Validators;

public class OwnershipValidatorTests
{
    private static readonly Guid Property = Guid.NewGuid(), Owner = Guid.NewGuid();

    [Fact]
    public void OwnerDetailsValidator_checks_names_and_contacts()
    {
        Check.Accepts(new OwnerDetailsValidator(), Samples.Owner with { Email = null });
        Check.Refuses(new OwnerDetailsValidator(), Samples.Owner with { Type = (OwnerType)99, NameAr = "", Email = "nope" }, "Type", "NameAr", "Email");
    }

    [Fact]
    public void CreateOwnerCommandValidator_needs_an_organization()
    {
        Check.Accepts(new CreateOwnerCommandValidator(), new CreateOwnerCommand(Guid.NewGuid(), Samples.Owner));
        Check.Refuses(new CreateOwnerCommandValidator(), new CreateOwnerCommand(Guid.Empty, Samples.Owner with { NameEn = "" }), "OrganizationId", "Details.NameEn");
    }

    [Fact]
    public void UpdateOwnerCommandValidator_checks_the_details()
    {
        Check.Accepts(new UpdateOwnerCommandValidator(), new UpdateOwnerCommand(Owner, Samples.Owner, 1));
        Check.Refuses(new UpdateOwnerCommandValidator(), new UpdateOwnerCommand(Owner, null!, 1), "Details");
    }

    [Fact]
    public void AssignOwnershipCommandValidator_checks_the_share_and_the_dates()
    {
        var valid = new AssignOwnershipCommand(Property, Owner, 33.3333m, Samples.Day, Samples.Day);
        Check.Accepts(new AssignOwnershipCommandValidator(), valid);
        Check.Refuses(new AssignOwnershipCommandValidator(), valid with { SharePercentage = 0 }, "SharePercentage");
        Check.Refuses(new AssignOwnershipCommandValidator(), valid with { SharePercentage = 100.01m }, "SharePercentage");
        Check.Refuses(new AssignOwnershipCommandValidator(), valid with { OwnerId = Guid.Empty, EffectiveTo = Samples.Day.AddDays(-1) }, "OwnerId", "EffectiveTo");
    }

    [Fact]
    public void EndOwnershipCommandValidator_needs_a_day()
    {
        Check.Accepts(new EndOwnershipCommandValidator(), new EndOwnershipCommand(Property, Owner, Samples.Day, 1));
        Check.Refuses(new EndOwnershipCommandValidator(), new EndOwnershipCommand(Property, Owner, default, 1), "LastDay");
    }

    [Fact]
    public void DraftAgreementCommandValidator_checks_the_reference_and_the_dates()
    {
        var valid = new DraftAgreementCommand(Property, Owner, AgreementType.Lease, AgreementCoverage.Property, null, "AG-1", Samples.Day, null);
        Check.Accepts(new DraftAgreementCommandValidator(), valid);
        Check.Refuses(new DraftAgreementCommandValidator(), valid with { ReferenceNumber = "", EndDate = Samples.Day.AddDays(-1) }, "ReferenceNumber", "EndDate");
    }

    [Fact]
    public void DraftAgreementCommandValidator_asks_which_part_is_covered_unless_it_is_everything()
    {
        var (validator, valid) = (new DraftAgreementCommandValidator(), new DraftAgreementCommand(Property, Owner, AgreementType.Fill, AgreementCoverage.Unit, Guid.NewGuid(), "AG-1", Samples.Day, null));
        Check.Accepts(validator, valid);
        foreach (var coverage in new[] { AgreementCoverage.Building, AgreementCoverage.Floor, AgreementCoverage.Unit })
        foreach (var place in new Guid?[] { null, Guid.Empty })
            Check.Refuses(validator, valid with { Coverage = coverage, PlaceId = place }, "PlaceId");
        Check.Refuses(validator, valid with { Coverage = AgreementCoverage.Property }, "PlaceId");
        Check.Refuses(validator, valid with { Type = (AgreementType)99, Coverage = (AgreementCoverage)99 }, "Type", "Coverage");
    }

    [Fact]
    public void ChangeAgreementStatusCommandValidator_knows_the_statuses()
    {
        Check.Accepts(new ChangeAgreementStatusCommandValidator(), new ChangeAgreementStatusCommand(Property, Owner, AgreementStatus.Active, 1));
        Check.Refuses(new ChangeAgreementStatusCommandValidator(), new ChangeAgreementStatusCommand(Property, Owner, (AgreementStatus)99, 1), "Status");
    }
}

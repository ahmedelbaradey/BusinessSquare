using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Inventory.Application.Features.PublicUnits.Queries.ListPublicUnits;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.AssignLead;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Commands.ChooseLeadContact;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListLeads;
using BusinessSquare.Modules.Leasing.Application.Features.Leads.Queries.ListMyLeads;
using BusinessSquare.Modules.Leasing.Application.Features.SpaceRequests.Commands.RequestSpace;
using BusinessSquare.Modules.Leasing.Application.Features.ViewingRequests.Commands.RequestViewing;
using BusinessSquare.Modules.Leasing.Application.Features.VisitorForms;
using BusinessSquare.Modules.Leasing.Domain;
using Xunit;

namespace BusinessSquare.UnitTests.Validators;

public class LeadValidatorTests
{
    [Fact]
    public void RequestViewingCommandValidator_needs_only_a_name_and_a_phone_number()
    {
        var (validator, valid) = (new RequestViewingCommandValidator(), Samples.ViewingRequest);
        Check.Accepts(validator, valid);
        Check.Accepts(validator, valid with { Email = "", Company = "", Notes = "", Phone = "٠١٠ ١٢٣٤ ٥٦٧٨" });
        Check.Refuses(validator, valid with { Name = " ", Phone = "" }, "Name", "Phone");
        Check.Refuses(validator, valid with { Phone = "0101234567" }, "Phone");
        Check.Refuses(validator, valid with { SubmissionId = Guid.Empty, UnitId = Guid.Empty, Language = "fr" }, "SubmissionId", "UnitId", "Language");
        Check.Refuses(validator, valid with { Email = "nope", ContactBy = (ContactMethod)9, TeamSize = 0, Notes = Samples.TooLong, Page = Samples.TooLong }, "Email", "ContactBy", "TeamSize", "Notes", "Page");
    }

    [Fact]
    public void RequestSpaceCommandValidator_needs_only_a_name_and_a_phone_number()
    {
        var (validator, valid) = (new RequestSpaceCommandValidator(), Samples.SpaceRequest);
        Check.Accepts(validator, valid);
        Check.Accepts(validator, valid with { AreaSqm = 1200.5m, City = "Giza", TeamSize = 150, DeliveryLevel = DeliveryLevel.Serviced, MoveInDate = Samples.Day, Company = "Studio" });
        Check.Refuses(validator, valid with { Name = " ", Phone = "12", SubmissionId = Guid.Empty, Language = "fr" }, "Name", "Phone", "SubmissionId", "Language");
        Check.Refuses(validator, valid with { AreaSqm = 0, City = Samples.TooLong, TeamSize = 0, DeliveryLevel = (DeliveryLevel)99, Company = Samples.TooLong }, "AreaSqm", "City", "TeamSize", "DeliveryLevel", "Company");
    }

    [Fact]
    public void VisitorFormValidator_checks_what_all_forms_share()
    {
        Check.Accepts(new VisitorFormValidator(), Samples.ViewingRequest);
        Check.Accepts(new VisitorFormValidator(), Samples.SpaceRequest with { Phone = "+966501234567", UtmCampaign = "autumn" });
        Check.Refuses(new VisitorFormValidator(), Samples.SpaceRequest with { Page = Samples.TooLong, UtmSource = Samples.TooLong, UtmMedium = Samples.TooLong, UtmCampaign = Samples.TooLong },
            "Page", "UtmSource", "UtmMedium", "UtmCampaign");
    }

    [Fact]
    public void ListLeadsQueryValidator_checks_the_page_and_the_status()
    {
        Check.Accepts(new ListLeadsQueryValidator(), new ListLeadsQuery());
        Check.Refuses(new ListLeadsQueryValidator(), new ListLeadsQuery(Page: 0, Delivery: (DeliveryStatus)9), "Page", "Delivery");
    }

    [Fact]
    public void ListMyLeadsQueryValidator_checks_the_page()
    {
        Check.Accepts(new ListMyLeadsQueryValidator(), new ListMyLeadsQuery());
        Check.Refuses(new ListMyLeadsQueryValidator(), new ListMyLeadsQuery(Page: 0), "Page");
    }

    [Fact]
    public void AssignLeadCommandValidator_needs_an_employee()
    {
        Check.Accepts(new AssignLeadCommandValidator(), new AssignLeadCommand(Guid.NewGuid(), Guid.NewGuid(), 1));
        Check.Refuses(new AssignLeadCommandValidator(), new AssignLeadCommand(Guid.NewGuid(), Guid.Empty, 1), "EmployeeId");
    }

    [Fact]
    public void ChooseLeadContactCommandValidator_needs_a_contact()
    {
        Check.Accepts(new ChooseLeadContactCommandValidator(), new ChooseLeadContactCommand(Guid.NewGuid(), "c-1"));
        Check.Refuses(new ChooseLeadContactCommandValidator(), new ChooseLeadContactCommand(Guid.NewGuid(), ""), "ContactId");
    }

    [Fact]
    public void ListPublicUnitsQueryValidator_checks_the_filters()
    {
        Check.Accepts(new ListPublicUnitsQueryValidator(), new ListPublicUnitsQuery());
        Check.Refuses(new ListPublicUnitsQueryValidator(), new ListPublicUnitsQuery(PageSize: 0, City: Samples.TooLong, Type: (UnitType)99, DeliveryLevel: (DeliveryLevel)99, AreaFrom: -1, AreaBelow: -1), "PageSize", "City", "Type", "DeliveryLevel", "AreaFrom", "AreaBelow");
    }
}

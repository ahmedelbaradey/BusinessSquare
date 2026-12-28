using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Features.Users.Queries.ListUsers;
using BusinessSquare.Modules.Inventory.Application.Features.Units.Queries.ListUnits;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Modules.Organizations.Application.Features.Organizations.Queries.ListOrganizations;
using BusinessSquare.Modules.Ownership.Application.Features.Owners.Queries.ListOwners;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Queries.ListProperties;
using BusinessSquare.Modules.Properties.Domain;
using BusinessSquare.Modules.Tenancy.Application.Features.Tenants.Queries.ListTenants;
using Xunit;

namespace BusinessSquare.UnitTests.Validators;

public class PagingValidatorTests
{
    [Fact]
    public void PagedQueryValidator_bounds_the_page()
    {
        var validator = new PagedQueryValidator();
        Check.Accepts(validator, new ListOwnersQuery(1, 100));
        Check.Refuses(validator, new ListOwnersQuery(0, 101, Samples.TooLong), "Page", "PageSize", "Search");
        Check.Refuses(validator, new ListOwnersQuery(1, 0), "PageSize");
    }

    // A list whose validator forgets the shared rules would let anyone ask for a million rows.
    [Fact]
    public void ListUsersQueryValidator_bounds_the_page() => Check.Refuses(new ListUsersQueryValidator(), new ListUsersQuery(1, 101), "PageSize");

    [Fact]
    public void ListOrganizationsQueryValidator_bounds_the_page() => Check.Refuses(new ListOrganizationsQueryValidator(), new ListOrganizationsQuery(1, 101), "PageSize");

    [Fact]
    public void ListTenantsQueryValidator_bounds_the_page() => Check.Refuses(new ListTenantsQueryValidator(), new ListTenantsQuery(1, 101), "PageSize");

    [Fact]
    public void ListOwnersQueryValidator_bounds_the_page() => Check.Refuses(new ListOwnersQueryValidator(), new ListOwnersQuery(1, 101), "PageSize");

    [Fact]
    public void ListPropertiesQueryValidator_bounds_the_page_and_knows_the_models()
    {
        Check.Accepts(new ListPropertiesQueryValidator(), new ListPropertiesQuery(OperatingModel: OperatingModel.MasterLease));
        Check.Refuses(new ListPropertiesQueryValidator(), new ListPropertiesQuery(1, 101, OperatingModel: (OperatingModel)99), "PageSize", "OperatingModel");
    }

    [Fact]
    public void ListUnitsQueryValidator_bounds_the_page_and_knows_the_statuses()
    {
        Check.Accepts(new ListUnitsQueryValidator(), new ListUnitsQuery(AvailabilityStatus: AvailabilityStatus.Available));
        Check.Refuses(new ListUnitsQueryValidator(),
            new ListUnitsQuery(1, 101, null, null, null, (UnitType)99, (PhysicalStatus)99, (AvailabilityStatus)99, (CommercialStatus)99, (PublicationStatus)99),
            "PageSize", "Type", "PhysicalStatus", "AvailabilityStatus", "CommercialStatus", "PublicationStatus");
    }
}

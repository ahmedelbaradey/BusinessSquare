using BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.AddBuilding;
using BusinessSquare.Modules.Properties.Application.Features.Buildings.Commands.UpdateBuilding;
using BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.AddFloor;
using BusinessSquare.Modules.Properties.Application.Features.Floors.Commands.UpdateFloor;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.CreateProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Commands.UpdateProperty;
using BusinessSquare.Modules.Properties.Application.Features.Properties.Common;
using BusinessSquare.Modules.Properties.Domain;
using Xunit;

namespace BusinessSquare.UnitTests.Validators;

public class PropertyValidatorTests
{
    [Fact]
    public void PropertyDetailsValidator_needs_both_languages_and_whole_coordinates()
    {
        var validator = new PropertyDetailsValidator();
        Check.Accepts(validator, Samples.Property with { Latitude = 30.02m, Longitude = 31.47m });
        Check.Refuses(validator, Samples.Property with { NameAr = "", AddressEn = "", City = "" }, "NameAr", "AddressEn", "City");
        Check.Refuses(validator, Samples.Property with { Latitude = 30 }, "Longitude");
        Check.Refuses(validator, Samples.Property with { Latitude = 91, Longitude = 181 }, "Latitude", "Longitude");
    }

    [Fact]
    public void CreatePropertyCommandValidator_checks_the_operator_code_and_details()
    {
        var valid = new CreatePropertyCommand(Guid.NewGuid(), "NC-90", OperatingModel.MasterLease, Samples.Property);
        Check.Accepts(new CreatePropertyCommandValidator(), valid);
        Check.Refuses(new CreatePropertyCommandValidator(),
            new CreatePropertyCommand(Guid.Empty, "no/slash", (OperatingModel)99, Samples.Property with { NameEn = "" }),
            "OperatorOrganizationId", "Code", "OperatingModel", "Details.NameEn");
        Check.Refuses(new CreatePropertyCommandValidator(), valid with { Details = null! }, "Details");
    }

    [Fact]
    public void UpdatePropertyCommandValidator_checks_the_details()
    {
        Check.Accepts(new UpdatePropertyCommandValidator(), new UpdatePropertyCommand(Guid.NewGuid(), Samples.Property, true, 1));
        Check.Refuses(new UpdatePropertyCommandValidator(), new UpdatePropertyCommand(Guid.NewGuid(), Samples.Property with { NameEn = "" }, true, 1), "Details.NameEn");
    }

    [Fact]
    public void AddBuildingCommandValidator_checks_the_code_and_names()
    {
        Check.Accepts(new AddBuildingCommandValidator(), new AddBuildingCommand(Guid.NewGuid(), "A", "مبنى", "Building"));
        Check.Refuses(new AddBuildingCommandValidator(), new AddBuildingCommand(Guid.NewGuid(), "", "", ""), "Code", "NameAr", "NameEn");
    }

    [Fact]
    public void UpdateBuildingCommandValidator_checks_the_names()
    {
        Check.Accepts(new UpdateBuildingCommandValidator(), new UpdateBuildingCommand(Guid.NewGuid(), Guid.NewGuid(), "مبنى", "Building", 1));
        Check.Refuses(new UpdateBuildingCommandValidator(), new UpdateBuildingCommand(Guid.NewGuid(), Guid.NewGuid(), "", "", 1), "NameAr", "NameEn");
    }

    [Theory]
    [InlineData(-10, null)]
    [InlineData(200, 0.5)]
    public void AddFloorCommandValidator_allows_basements_and_towers(int number, double? area) =>
        Check.Accepts(new AddFloorCommandValidator(), new AddFloorCommand(Guid.NewGuid(), Guid.NewGuid(), number, (decimal?)area));

    [Fact]
    public void AddFloorCommandValidator_refuses_impossible_floors() =>
        Check.Refuses(new AddFloorCommandValidator(), new AddFloorCommand(Guid.NewGuid(), Guid.NewGuid(), -11, 0), "Number", "GrossAreaSqm");

    [Fact]
    public void UpdateFloorCommandValidator_checks_the_area()
    {
        Check.Accepts(new UpdateFloorCommandValidator(), new UpdateFloorCommand(Guid.NewGuid(), Guid.NewGuid(), null, 1));
        Check.Refuses(new UpdateFloorCommandValidator(), new UpdateFloorCommand(Guid.NewGuid(), Guid.NewGuid(), -1, 1), "GrossAreaSqm");
    }
}

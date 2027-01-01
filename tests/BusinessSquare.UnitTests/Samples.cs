using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.CreateUser;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Modules.Leasing.Application.Features.SpaceRequests.Commands.RequestSpace;
using BusinessSquare.Modules.Leasing.Application.Features.ViewingRequests.Commands.RequestViewing;
using BusinessSquare.Modules.Leasing.Domain;
using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Modules.Properties.Domain;

namespace BusinessSquare.UnitTests;

/// <summary>Valid input, for tests to use as it is or to break one field at a time.</summary>
internal static class Samples
{
    public static readonly PropertyDetails Property = new("برج", "Tower", null, null, "Cairo", "New Cairo", "شارع التسعين", "90th Street", null, null);
    public static readonly UnitDetails UnitDetails = new(UnitType.PrivateOffice, 50, 5, null, null, null, null, [DeliveryLevel.FullyFinished]);
    public static readonly OwnerDetails Owner = new(OwnerType.Company, "شركة", "Company", null, "owner@example.com", null);
    public static readonly DateOnly Day = new(2026, 1, 1);
    public static readonly string TooLong = new('x', 5000);

    public static readonly CreateUserCommand User =
        new("Sara Adel", "sara@example.com", null, "ar", "Test-Passw0rd!", [], [new(Guid.NewGuid(), ["Finance"])]);

    public static readonly RequestViewingCommand ViewingRequest = new(
        Guid.NewGuid(), Guid.NewGuid(), "Sara Adel", "01012345678", null, null, ContactMethod.PhoneCall, null, null, null, "ar", null, null, null, null);

    public static readonly RequestSpaceCommand SpaceRequest = new(
        Guid.NewGuid(), null, null, null, null, null, "Sara Adel", "01012345678", null, "ar", null, null, null, null);

    /// <summary>From someone who asked for no unit in particular.</summary>
    public static Lead LeadWithoutUnit() => BusinessSquare.Modules.Leasing.Domain.Lead.ForSpace(Guid.NewGuid(), "BS-98765432", Guid.NewGuid(),
        new SpaceWishes("New Cairo", 1200, DeliveryLevel.CoreAndShell), new Visitor("Sara Adel", "+201012345678", null, null),
        new ViewingWishes(ContactMethod.PhoneCall, 150, null, null), new LeadOrigin("ar", null, null, null, null));

    public static Lead Lead(string? campaign = null) => BusinessSquare.Modules.Leasing.Domain.Lead.ForUnit(Guid.NewGuid(), "BS-23456789",
        new RequestedUnit(Guid.NewGuid(), "A-101", Guid.NewGuid(), Guid.NewGuid()), new Visitor("Sara Adel", "+201012345678", null, null),
        new ViewingWishes(ContactMethod.PhoneCall, null, null, null), new LeadOrigin("ar", null, "meta", null, campaign));

    public static Unit Unit() => BusinessSquare.Modules.Inventory.Domain.Unit.Create("A-101", new UnitLocation(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()), UnitDetails);

    public static PaginatedResult<T> Page<T>(params T[] items) => new(items, 1, 20, items.Length);
}

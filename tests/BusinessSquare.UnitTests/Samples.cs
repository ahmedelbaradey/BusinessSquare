using BusinessSquare.BuildingBlocks.Application;
using BusinessSquare.Modules.Identity.Application.Features.Users.Commands.CreateUser;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Inventory.Domain;
using BusinessSquare.Modules.Ownership.Domain;
using BusinessSquare.Modules.Properties.Domain;

namespace BusinessSquare.UnitTests;

/// <summary>Valid input, for tests to use as it is or to break one field at a time.</summary>
internal static class Samples
{
    public static readonly PropertyDetails Property = new("برج", "Tower", null, null, "Cairo", "New Cairo", "شارع التسعين", "90th Street", null, null);
    public static readonly UnitDetails UnitDetails = new(UnitType.PrivateOffice, 50, 5, null, null, null, null);
    public static readonly OwnerDetails Owner = new(OwnerType.Company, "شركة", "Company", null, "owner@example.com", null);
    public static readonly DateOnly Day = new(2026, 1, 1);
    public static readonly string TooLong = new('x', 5000);

    public static readonly CreateUserCommand User =
        new("Sara Adel", "sara@example.com", null, "ar", "Test-Passw0rd!", ["Finance"], [Guid.NewGuid()]);

    public static Unit Unit() => BusinessSquare.Modules.Inventory.Domain.Unit.Create("A-101", new UnitLocation(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()), UnitDetails);

    public static PaginatedResult<T> Page<T>(params T[] items) => new(items, 1, 20, items.Length);
}

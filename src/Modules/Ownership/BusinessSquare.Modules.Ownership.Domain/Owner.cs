using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Ownership.Domain;

/// <summary>A party that holds title to property. Not a user account, not an operator and not a tenant.</summary>
public sealed class Owner : AuditedEntity
{
    private Owner() { }

    /// <summary>The operating organization that keeps this owner on its books.</summary>
    public Guid RegisteredByOrganizationId { get; private init; }
    public OwnerType Type { get; private set; }
    public string NameAr { get; private set; } = "";
    public string NameEn { get; private set; } = "";

    /// <summary>National id for a person, commercial registration number for a company.</summary>
    public string? IdentificationNumber { get; private set; }
    public string? Email { get; private set; }
    public string? Phone { get; private set; }

    public static Owner Create(Guid registeredByOrganizationId, OwnerDetails details)
    {
        var owner = new Owner { RegisteredByOrganizationId = registeredByOrganizationId };
        owner.Update(details);
        return owner;
    }

    public void Update(OwnerDetails details)
    {
        Type = details.Type;
        NameAr = details.NameAr;
        NameEn = details.NameEn;
        IdentificationNumber = details.IdentificationNumber;
        Email = details.Email;
        Phone = details.Phone;
    }
}

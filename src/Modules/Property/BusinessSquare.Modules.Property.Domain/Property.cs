using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Properties.Domain;

public sealed class Property : AuditedEntity
{
    private readonly List<Building> _buildings = [];
    private Property() { }

    /// <summary>The organization that runs the property. Fixed: a change of operator is a business process, not an edit.</summary>
    public Guid OperatorOrganizationId { get; private init; }
    public string Code { get; private init; } = "";
    public OperatingModel OperatingModel { get; private init; }
    public string NameAr { get; private set; } = "";
    public string NameEn { get; private set; } = "";
    public string? DescriptionAr { get; private set; }
    public string? DescriptionEn { get; private set; }
    public string Governorate { get; private set; } = "";
    public string City { get; private set; } = "";
    public string AddressAr { get; private set; } = "";
    public string AddressEn { get; private set; } = "";
    public decimal? Latitude { get; private set; }
    public decimal? Longitude { get; private set; }
    public bool IsActive { get; private set; } = true;
    public IReadOnlyCollection<Building> Buildings => _buildings;

    public static Property Create(Guid operatorOrganizationId, string code, OperatingModel model, PropertyDetails details)
    {
        var property = new Property { OperatorOrganizationId = operatorOrganizationId, Code = code, OperatingModel = model };
        property.Update(details, isActive: true);
        return property;
    }

    public void Update(PropertyDetails details, bool isActive)
    {
        NameAr = details.NameAr;
        NameEn = details.NameEn;
        DescriptionAr = details.DescriptionAr;
        DescriptionEn = details.DescriptionEn;
        Governorate = details.Governorate;
        City = details.City;
        AddressAr = details.AddressAr;
        AddressEn = details.AddressEn;
        Latitude = details.Latitude;
        Longitude = details.Longitude;
        IsActive = isActive;
    }
}

using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Properties.Domain;

public sealed class Building : AuditedEntity
{
    private readonly List<Floor> _floors = [];
    private Building() { }
    public Building(Guid propertyId, string code, string nameAr, string nameEn)
    {
        PropertyId = propertyId;
        Code = code;
        Rename(nameAr, nameEn);
    }

    public Guid PropertyId { get; private init; }
    public Property Property { get; private init; } = null!;
    public string Code { get; private init; } = "";
    public string NameAr { get; private set; } = "";
    public string NameEn { get; private set; } = "";
    public IReadOnlyCollection<Floor> Floors => _floors;

    public void Rename(string nameAr, string nameEn)
    {
        NameAr = nameAr;
        NameEn = nameEn;
    }
}

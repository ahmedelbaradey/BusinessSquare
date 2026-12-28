using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Properties.Domain;

public sealed class Floor : AuditedEntity
{
    private Floor() { }
    public Floor(Guid buildingId, int number, decimal? grossAreaSqm)
    {
        BuildingId = buildingId;
        Number = number;
        GrossAreaSqm = grossAreaSqm;
    }

    public Guid BuildingId { get; private init; }
    public Building Building { get; private init; } = null!;

    /// <summary>0 is the ground floor; basements are negative.</summary>
    public int Number { get; private init; }
    public decimal? GrossAreaSqm { get; private set; }

    public void ChangeArea(decimal? grossAreaSqm) => GrossAreaSqm = grossAreaSqm;
}

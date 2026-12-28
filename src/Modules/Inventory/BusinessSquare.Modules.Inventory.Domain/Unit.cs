using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

namespace BusinessSquare.Modules.Inventory.Domain;

/// <summary>
/// A rentable space. Its four statuses are independent, but always hold together:
/// usable (available, reserved or occupied) requires Ready; occupied requires Leased; leased is never Available;
/// published requires Available and Offered.
/// </summary>
public sealed class Unit : AuditedEntity
{
    public const int MaxMedia = 30;

    private readonly List<UnitMedia> _media = [];
    private Unit() { }

    // Copied from the floor's property. Kept here so units can be isolated and filtered without leaving the module.
    public Guid OperatorOrganizationId { get; private init; }
    public Guid PropertyId { get; private init; }
    public Guid BuildingId { get; private set; }
    public Guid FloorId { get; private set; }

    public string Code { get; private init; } = "";
    public UnitType Type { get; private set; }
    public decimal AreaSqm { get; private set; }
    public int? Capacity { get; private set; }
    public string? NameAr { get; private set; }
    public string? NameEn { get; private set; }
    public string? DescriptionAr { get; private set; }
    public string? DescriptionEn { get; private set; }

    public PhysicalStatus PhysicalStatus { get; private set; } = PhysicalStatus.CoreAndShell;
    public AvailabilityStatus AvailabilityStatus { get; private set; } = AvailabilityStatus.Unavailable;
    public CommercialStatus CommercialStatus { get; private set; } = CommercialStatus.NotOffered;
    public PublicationStatus PublicationStatus { get; private set; } = PublicationStatus.Draft;
    public IReadOnlyCollection<UnitMedia> Media => _media;

    public static Unit Create(string code, UnitLocation location, UnitDetails details)
    {
        var unit = new Unit
        {
            Code = code, PropertyId = location.PropertyId, OperatorOrganizationId = location.OperatorOrganizationId,
            BuildingId = location.BuildingId, FloorId = location.FloorId
        };
        unit.ChangeDetails(details);
        return unit;
    }

    public void Update(UnitLocation location, UnitDetails details)
    {
        if (location.PropertyId != PropertyId) throw new BusinessRuleException(UnitErrorCodes.CannotChangeProperty);
        BuildingId = location.BuildingId;
        FloorId = location.FloorId;
        ChangeDetails(details);
    }

    public void ChangePhysicalStatus(PhysicalStatus next)
    {
        UnitTransitions.Physical.EnsureCanMove(PhysicalStatus, next);
        if (next != PhysicalStatus.Ready && AvailabilityStatus != AvailabilityStatus.Unavailable)
            throw new BusinessRuleException(UnitErrorCodes.MustBeUnavailableFirst);
        PhysicalStatus = next;
    }

    public void ChangeAvailability(AvailabilityStatus next)
    {
        UnitTransitions.Availability.EnsureCanMove(AvailabilityStatus, next);
        if (next != AvailabilityStatus.Unavailable && PhysicalStatus != PhysicalStatus.Ready)
            throw new BusinessRuleException(UnitErrorCodes.MustBeReadyFirst);
        if (next == AvailabilityStatus.Occupied && CommercialStatus != CommercialStatus.Leased)
            throw new BusinessRuleException(UnitErrorCodes.MustBeLeasedFirst);
        if (next == AvailabilityStatus.Available && CommercialStatus == CommercialStatus.Leased)
            throw new BusinessRuleException(UnitErrorCodes.LeaseMustEndFirst);
        AvailabilityStatus = next;
        WithdrawIfNotMarketable();
    }

    public void ChangeCommercialStatus(CommercialStatus next)
    {
        UnitTransitions.Commercial.EnsureCanMove(CommercialStatus, next);
        if (AvailabilityStatus == AvailabilityStatus.Occupied)
            throw new BusinessRuleException(UnitErrorCodes.MustBeVacatedFirst);
        if (next == CommercialStatus.Leased && AvailabilityStatus == AvailabilityStatus.Available)
            throw new BusinessRuleException(UnitErrorCodes.MustBeReservedFirst);
        CommercialStatus = next;
        WithdrawIfNotMarketable();
    }

    public void Publish()
    {
        if (!IsMarketable) throw new BusinessRuleException(UnitErrorCodes.NotMarketable);
        PublicationStatus = PublicationStatus.Published;
    }

    public void Unpublish()
    {
        if (PublicationStatus != PublicationStatus.Published) throw new BusinessRuleException(UnitErrorCodes.NotPublished);
        PublicationStatus = PublicationStatus.Unpublished;
    }

    public void EnsureCanBeDeleted()
    {
        if (AvailabilityStatus is AvailabilityStatus.Occupied or AvailabilityStatus.Reserved || CommercialStatus == CommercialStatus.Leased)
            throw new BusinessRuleException(UnitErrorCodes.InUse);
    }

    public UnitMedia AddMedia(UnitMediaKind kind, string storageKey, string fileName, string contentType, long sizeBytes)
    {
        if (_media.Count >= MaxMedia) throw new BusinessRuleException(UnitErrorCodes.TooManyFiles, MaxMedia);
        var media = new UnitMedia(Id, kind, storageKey, fileName, contentType, sizeBytes);
        _media.Add(media);
        return media;
    }

    private bool IsMarketable => AvailabilityStatus == AvailabilityStatus.Available && CommercialStatus == CommercialStatus.Offered;

    /// <summary>A unit that can no longer be rented leaves the public website at once.</summary>
    private void WithdrawIfNotMarketable()
    {
        if (PublicationStatus == PublicationStatus.Published && !IsMarketable)
            PublicationStatus = PublicationStatus.Unpublished;
    }

    private void ChangeDetails(UnitDetails details)
    {
        Type = details.Type;
        AreaSqm = details.AreaSqm;
        Capacity = details.Capacity;
        NameAr = details.NameAr;
        NameEn = details.NameEn;
        DescriptionAr = details.DescriptionAr;
        DescriptionEn = details.DescriptionEn;
    }
}

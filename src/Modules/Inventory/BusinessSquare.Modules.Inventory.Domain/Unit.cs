using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

namespace BusinessSquare.Modules.Inventory.Domain;

/// <summary>
/// A rentable space. Its four statuses answer separate questions, but always hold together:
/// only a vacant unit can be blocked or off the market; a blocked one has a reason and an end date;
/// a published one is ready, open and vacant, and has an image and a delivery level.
/// </summary>
public sealed class Unit : AuditedEntity
{
    public const int MaxMedia = 30;
    public const int MaxBlockReason = 500;

    private readonly List<UnitMedia> _media = [];
    private Unit() { }

    // Copied from the floor's property. Kept here so units can be isolated and filtered without leaving the module.
    public Guid OperatorOrganizationId { get; private init; }
    public Guid PropertyId { get; private init; }
    public Guid BuildingId { get; private set; }
    public Guid FloorId { get; private set; }

    public string Code { get; private init; } = "";
    public UnitType Type { get; private set; }

    /// <summary>What the visitor can choose from (R40), from the barest up.</summary>
    public IReadOnlyList<DeliveryLevel> DeliveryLevels { get; private set; } = [];
    public decimal AreaSqm { get; private set; }
    public int? Capacity { get; private set; }
    public string? NameAr { get; private set; }
    public string? NameEn { get; private set; }
    public string? DescriptionAr { get; private set; }
    public string? DescriptionEn { get; private set; }

    public PhysicalStatus PhysicalStatus { get; private set; } = PhysicalStatus.AwaitingInspection;
    public AvailabilityStatus AvailabilityStatus { get; private set; } = AvailabilityStatus.OffMarket;
    public string? BlockReason { get; private set; }
    public DateOnly? BlockedUntil { get; private set; }
    public CommercialStatus CommercialStatus { get; private set; } = CommercialStatus.Vacant;
    public PublicationStatus PublicationStatus { get; private set; } = PublicationStatus.Hidden;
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
        PhysicalStatus = next;
        HideIfNotLettable();
    }

    /// <summary>Opens the unit or takes it off the market. To block it, use <see cref="Block"/>.</summary>
    public void ChangeAvailability(AvailabilityStatus next)
    {
        if (next == AvailabilityStatus.Blocked) throw new BusinessRuleException(UnitErrorCodes.BlockNeedsReason);
        MoveAvailability(next);
        (BlockReason, BlockedUntil) = (null, null);
    }

    public void Block(string reason, DateOnly until, DateOnly today)
    {
        if (until < today) throw new BusinessRuleException(UnitErrorCodes.BlockEndPassed);
        MoveAvailability(AvailabilityStatus.Blocked);
        (BlockReason, BlockedUntil) = (reason, until);
    }

    /// <summary>A unit someone has left waits for an inspection before it can be let again.</summary>
    public void ChangeCommercialStatus(CommercialStatus next)
    {
        UnitTransitions.Commercial.EnsureCanMove(CommercialStatus, next);
        if (next != CommercialStatus.Vacant && AvailabilityStatus != AvailabilityStatus.Open)
            throw new BusinessRuleException(UnitErrorCodes.MustBeOpenFirst);
        if (next == CommercialStatus.Occupied && PhysicalStatus != PhysicalStatus.Ready)
            throw new BusinessRuleException(UnitErrorCodes.MustBeReadyFirst);
        if (CommercialStatus == CommercialStatus.Occupied) PhysicalStatus = PhysicalStatus.AwaitingInspection;
        CommercialStatus = next;
        HideIfNotLettable();
    }

    /// <summary>Needs the unit's files to be loaded.</summary>
    public void Publish()
    {
        if (!IsLettable) throw new BusinessRuleException(UnitErrorCodes.NotMarketable);
        if (DeliveryLevels.Count == 0) throw new BusinessRuleException(UnitErrorCodes.DeliveryLevelRequired);
        if (!Images.Any()) throw new BusinessRuleException(UnitErrorCodes.PhotoRequired);
        PublicationStatus = PublicationStatus.Published;
    }

    public void Unpublish()
    {
        if (PublicationStatus != PublicationStatus.Published) throw new BusinessRuleException(UnitErrorCodes.NotPublished);
        PublicationStatus = PublicationStatus.Hidden;
    }

    public void EnsureCanBeDeleted()
    {
        if (CommercialStatus != CommercialStatus.Vacant) throw new BusinessRuleException(UnitErrorCodes.InUse);
    }

    public UnitMedia AddMedia(UnitMediaKind kind, string storageKey, string fileName, string contentType, long sizeBytes)
    {
        if (_media.Count >= MaxMedia) throw new BusinessRuleException(UnitErrorCodes.TooManyFiles, MaxMedia);
        var media = new UnitMedia(Id, kind, storageKey, fileName, contentType, sizeBytes);
        _media.Add(media);
        return media;
    }

    /// <summary>Returns the file to delete. A published unit that loses its last image is hidden. Needs the unit's files to be loaded.</summary>
    public UnitMedia ReleaseMedia(Guid mediaId)
    {
        var media = _media.SingleOrDefault(x => x.Id == mediaId) ?? throw new NotFoundException(UnitErrorCodes.FileNotFound);
        if (Images.All(x => x == media)) PublicationStatus = PublicationStatus.Hidden;
        return media;
    }

    private IEnumerable<UnitMedia> Images => _media.Where(x => x.Kind == UnitMediaKind.Image);

    private bool IsLettable => UnitLabels.For(PhysicalStatus, AvailabilityStatus, CommercialStatus) == UnitLabel.Available;

    private void MoveAvailability(AvailabilityStatus next)
    {
        UnitTransitions.Availability.EnsureCanMove(AvailabilityStatus, next);
        if (CommercialStatus != CommercialStatus.Vacant) throw new BusinessRuleException(UnitErrorCodes.MustBeVacantFirst);
        AvailabilityStatus = next;
        HideIfNotLettable();
    }

    /// <summary>A unit that can no longer be let leaves the public website at once. It returns only when someone publishes it again.</summary>
    private void HideIfNotLettable()
    {
        if (!IsLettable) PublicationStatus = PublicationStatus.Hidden;
    }

    private void ChangeDetails(UnitDetails details)
    {
        IReadOnlyList<DeliveryLevel> levels = [.. (details.DeliveryLevels ?? []).Distinct().Order()];
        if (levels.Count == 0 && PublicationStatus == PublicationStatus.Published) throw new BusinessRuleException(UnitErrorCodes.DeliveryLevelRequired);
        DeliveryLevels = levels;
        Type = details.Type;
        AreaSqm = details.AreaSqm;
        Capacity = details.Capacity;
        NameAr = details.NameAr;
        NameEn = details.NameEn;
        DescriptionAr = details.DescriptionAr;
        DescriptionEn = details.DescriptionEn;
    }
}

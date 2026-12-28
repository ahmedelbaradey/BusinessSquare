using BusinessSquare.BuildingBlocks.Domain;

namespace BusinessSquare.Modules.Inventory.Domain;

public sealed class UnitMedia : AuditedEntity
{
    private UnitMedia() { }

    internal UnitMedia(Guid unitId, UnitMediaKind kind, string storageKey, string fileName, string contentType, long sizeBytes)
    {
        UnitId = unitId;
        Kind = kind;
        StorageKey = storageKey;
        FileName = fileName;
        ContentType = contentType;
        SizeBytes = sizeBytes;
    }

    public Guid UnitId { get; private init; }
    public Unit Unit { get; private init; } = null!;
    public UnitMediaKind Kind { get; private init; }
    public string StorageKey { get; private init; } = "";
    public string FileName { get; private init; } = "";
    public string ContentType { get; private init; } = "";
    public long SizeBytes { get; private init; }
}

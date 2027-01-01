namespace BusinessSquare.BuildingBlocks.Domain;

/// <summary>How a space is handed over (R40). Not a status: a unit offers one or more. Shared, because visitors also ask for one.</summary>
public enum DeliveryLevel { CoreAndShell, FullyFinished, Furnished, Serviced }

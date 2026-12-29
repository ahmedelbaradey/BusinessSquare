namespace BusinessSquare.Modules.Ownership.Domain;

/// <summary>
/// Management: we run the place for the owner. Lease: we rent it from the owner and let it again. RevenueSharing: we divide what it
/// earns. Fill: we only find customers for it.
/// </summary>
public enum AgreementType { Management, Lease, RevenueSharing, Fill }

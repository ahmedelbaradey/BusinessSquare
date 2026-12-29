namespace BusinessSquare.Modules.Inventory.Domain;

/// <summary>Whether someone has the space. Signed means a signed contract, before the handover.</summary>
public enum CommercialStatus { Vacant, Reserved, Signed, Occupied }

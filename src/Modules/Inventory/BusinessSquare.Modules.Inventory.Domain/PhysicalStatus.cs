namespace BusinessSquare.Modules.Inventory.Domain;

/// <summary>What condition the space is in. A new unit, and one a tenant has left, waits for an inspection.</summary>
public enum PhysicalStatus { AwaitingInspection, Ready, UnderMaintenance }

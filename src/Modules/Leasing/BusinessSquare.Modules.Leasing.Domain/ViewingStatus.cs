namespace BusinessSquare.Modules.Leasing.Domain;

/// <summary>A viewing is confirmed from the start. Until somebody sets a time there is only the visitor's request.</summary>
public enum ViewingStatus { Confirmed, Cancelled, Done }

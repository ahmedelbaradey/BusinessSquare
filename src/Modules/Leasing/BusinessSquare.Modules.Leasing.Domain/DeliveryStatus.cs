namespace BusinessSquare.Modules.Leasing.Domain;

/// <summary>How far a request is on its way to the CRM.</summary>
public enum DeliveryStatus
{
    Waiting,
    /// <summary>The phone number and the email belong to two different contacts, so a person has to choose (R07).</summary>
    NeedsContactChoice,
    Delivered
}

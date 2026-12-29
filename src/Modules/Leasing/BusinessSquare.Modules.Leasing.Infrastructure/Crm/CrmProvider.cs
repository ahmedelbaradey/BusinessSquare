namespace BusinessSquare.Modules.Leasing.Infrastructure.Crm;

public enum CrmProvider
{
    /// <summary>Nothing is connected: requests are kept and wait.</summary>
    None,
    /// <summary>A stand-in in our own database, for development and tests. HubSpot takes its place once there is access to it.</summary>
    StandIn
}

namespace BusinessSquare.IntegrationTests;

/// <summary>The API as it is before anybody has given it access to a CRM.</summary>
public class UnconnectedApiFactory : ApiFactory
{
    protected override string Crm => "None";
}

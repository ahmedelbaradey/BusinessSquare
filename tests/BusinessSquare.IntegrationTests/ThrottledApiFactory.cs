namespace BusinessSquare.IntegrationTests;

public class ThrottledApiFactory : ApiFactory
{
    protected override int AuthRequestsPerMinute => 3;
}

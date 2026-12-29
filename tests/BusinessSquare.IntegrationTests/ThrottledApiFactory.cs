namespace BusinessSquare.IntegrationTests;

public class ThrottledApiFactory : ApiFactory
{
    protected override int AuthRequestsPerMinute => 3;
    protected override int VisitorRequestsPerMinute => 3;
}

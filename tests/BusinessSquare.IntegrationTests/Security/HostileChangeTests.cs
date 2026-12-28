using BusinessSquare.IntegrationTests.Samples;
using Xunit;

namespace BusinessSquare.IntegrationTests.Security;

public class HostileChangeTests(ApiFactory api) : HostileFields(api)
{
    public static TheoryData<string> Operations => new(RequestSamples.Operations.Where(x => x.StartsWith("PUT")));

    [Theory, MemberData(nameof(Operations))]
    public Task No_value_in_any_field_breaks_an_endpoint(string operation) => TryEveryFieldAsync(operation);
}

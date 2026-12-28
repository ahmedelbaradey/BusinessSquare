using System.Reflection;
using Xunit;
using Xunit.Sdk;

namespace BusinessSquare.IntegrationTests.Endpoints;

/// <summary>
/// Names the endpoint a test is about, as "METHOD template". The test fails unless that endpoint really answered with success.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class CoversAttribute(string operation) : BeforeAfterTestAttribute
{
    public string Operation => operation;

    public override void Before(MethodInfo methodUnderTest) => CallLog.Start();

    public override void After(MethodInfo methodUnderTest) => Assert.True(
        CallLog.Calls.Any(x => x.Status is >= 200 and < 300 && ApiDescription.Saved.OperationOf(x.Method, x.Path) == operation),
        $"The test says it covers {operation}, but that endpoint never answered with success.");
}

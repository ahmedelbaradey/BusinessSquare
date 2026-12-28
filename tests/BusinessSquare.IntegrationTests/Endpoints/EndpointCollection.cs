using Xunit;

namespace BusinessSquare.IntegrationTests.Endpoints;

/// <summary>The endpoint tests share one API and database; each makes the records it needs.</summary>
[CollectionDefinition(Name)]
public sealed class EndpointCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "Endpoints";
}

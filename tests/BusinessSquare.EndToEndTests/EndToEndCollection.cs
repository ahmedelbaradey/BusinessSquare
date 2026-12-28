using Xunit;

namespace BusinessSquare.EndToEndTests;

/// <summary>All journeys use the same running system, one after another.</summary>
[CollectionDefinition(Name)]
public sealed class EndToEndCollection : ICollectionFixture<TestedSystem>
{
    public const string Name = "End to end";
}

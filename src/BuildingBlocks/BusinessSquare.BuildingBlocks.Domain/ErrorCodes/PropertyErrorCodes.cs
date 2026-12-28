namespace BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

/// <summary>Expected failures about: property. Each code is also the key of its message in SharedResources.</summary>
public static class PropertyErrorCodes
{
    public const string NotFound = "property.not_found";
    public const string NotEmpty = "property.not_empty";
}

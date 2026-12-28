namespace BusinessSquare.BuildingBlocks.Domain.ErrorCodes;

/// <summary>Expected failures about: auth. Each code is also the key of its message in SharedResources.</summary>
public static class AuthErrorCodes
{
    public const string Required = "auth.required";
    public const string InvalidCredentials = "auth.invalid_credentials";
    public const string InvalidRefreshToken = "auth.invalid_refresh_token";
    public const string WrongPassword = "auth.wrong_password";
    public const string WeakPassword = "auth.weak_password";
}

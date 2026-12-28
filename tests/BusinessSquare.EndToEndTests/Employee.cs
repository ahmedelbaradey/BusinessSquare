using BusinessSquare.IntegrationTests;

namespace BusinessSquare.EndToEndTests;

/// <summary>Someone with an account, signed in.</summary>
public sealed record Employee(ApiClient Api, Guid Id, string Email, string Password);

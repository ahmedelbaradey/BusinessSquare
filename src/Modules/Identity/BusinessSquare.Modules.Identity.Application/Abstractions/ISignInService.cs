using BusinessSquare.Modules.Identity.Application.Features.Authentication.Dtos;

namespace BusinessSquare.Modules.Identity.Application.Abstractions;

public interface ISignInService
{
    /// <summary>Null when the credentials are wrong, the account is locked out or it is suspended.</summary>
    Task<AuthTokens?> SignInAsync(string email, string password, ClientInfo client, CancellationToken ct);
}

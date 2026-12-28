using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Application.Features.Authentication.Dtos;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Authentication;

internal sealed class SignInService(
    IdentityModuleDbContext db, UserManager<User> users, SignInManager<User> signIn, IPasswordHasher<User> hasher, AuthTokenIssuer issuer,
    UserAuditTrail audit, JwtSettings settings, TimeProvider clock, ILogger<SignInService> logger) : ISignInService
{
    public async Task<AuthTokens?> SignInAsync(string email, string password, ClientInfo client, CancellationToken ct)
    {
        var user = await users.FindByEmailAsync(email);
        if (user is null)
        {
            // Spend the same time as a real check, so response time does not reveal which emails exist.
            hasher.HashPassword(new User(), password);
            logger.LogInformation("Sign-in failed for an unknown account from {IpAddress}", client.IpAddress);
            return null;
        }

        var result = await signIn.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);
        if (!result.Succeeded || user.AccountStatus != AccountStatus.Active)
        {
            audit.RecordOwn(user.Id, "SignInFailed", result.IsLockedOut ? "LockedOut" : result.Succeeded ? "Suspended" : "WrongPassword");
            logger.LogInformation("Sign-in failed for user {UserId} from {IpAddress}", user.Id, client.IpAddress);
            return null;
        }

        var now = clock.GetUtcNow();
        var session = new UserSession
        {
            UserId = user.Id,
            CreatedAt = now,
            LastActivityAt = now,
            ExpiresAt = now.AddDays(settings.RefreshTokenDays),
            IpAddress = Truncate(client.IpAddress, 64),
            UserAgent = Truncate(client.UserAgent, 300)
        };
        db.Sessions.Add(session);
        audit.RecordOwn(user.Id, "SignedIn", null);
        return await issuer.IssueAsync(user, session, ct);
    }

    private static string? Truncate(string? value, int length) => value?.Length > length ? value[..length] : value;
}

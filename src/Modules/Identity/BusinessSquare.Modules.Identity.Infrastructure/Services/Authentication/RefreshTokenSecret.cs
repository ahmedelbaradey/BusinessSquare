using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace BusinessSquare.Modules.Identity.Infrastructure.Services.Authentication;

/// <summary>The opaque value a client holds. Only its hash is ever stored.</summary>
internal static class RefreshTokenSecret
{
    public static string Generate() => Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(32));

    public static string Hash(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}

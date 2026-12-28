using System.Security.Claims;
using BusinessSquare.BuildingBlocks.Infrastructure;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Services.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace BusinessSquare.Modules.Identity.Infrastructure.Authentication;

/// <summary>Accepts the access tokens this module issues, for as long as their session is live.</summary>
internal static class TokenAuthentication
{
    public static IServiceCollection AddTokenAuthentication(this IServiceCollection services)
    {
        services.AddSingleton(provider =>
        {
            var settings = provider.GetRequiredService<IConfiguration>().GetSection(JwtSettings.Section).Get<JwtSettings>() ?? new JwtSettings();
            settings.Validate();
            return settings;
        });

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme).Configure<JwtSettings>((options, settings) =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidIssuer = settings.Issuer,
                ValidAudience = settings.Audience,
                IssuerSigningKey = settings.SigningKey,
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ClockSkew = TimeSpan.FromSeconds(30),
                NameClaimType = TokenClaims.Name,
                RoleClaimType = TokenClaims.Role
            };
            options.Events = new JwtBearerEvents
            {
                // A valid signature is not enough: signing out or suspending a user must take effect immediately.
                OnTokenValidated = async context =>
                {
                    var sessions = context.HttpContext.RequestServices.GetRequiredService<ISessionValidator>();
                    if (!Guid.TryParse(context.Principal?.FindFirstValue(TokenClaims.SessionId), out var sessionId)
                        || !await sessions.IsActiveAsync(sessionId, context.HttpContext.RequestAborted))
                        context.Fail("The session has ended.");
                }
            };
        });
        return services;
    }
}

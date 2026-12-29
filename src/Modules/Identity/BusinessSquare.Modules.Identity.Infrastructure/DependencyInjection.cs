using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Identity.Application.Abstractions;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Modules.Identity.Infrastructure.Authentication;
using BusinessSquare.Modules.Identity.Infrastructure.Persistence;
using BusinessSquare.Modules.Identity.Infrastructure.Services;
using BusinessSquare.Modules.Identity.Infrastructure.Services.Authentication;
using BusinessSquare.Modules.Identity.Infrastructure.Services.Roles;
using BusinessSquare.Modules.Identity.Infrastructure.Services.Sessions;
using BusinessSquare.Modules.Identity.Infrastructure.Services.Users;
using BusinessSquare.Shared.Contracts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessSquare.Modules.Identity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleDbContext<IdentityModuleDbContext>(IdentityModuleDbContext.Schema);
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(IdentityUnitOfWork<,>));

        services.AddIdentityCore<User>(options =>
            {
                options.Password.RequiredLength = 10;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<Role>()
            .AddSignInManager()
            .AddEntityFrameworkStores<IdentityModuleDbContext>();

        services.AddScoped<IdentitySeeder>();
        services.AddScoped<UserAuditTrail>();

        services.AddScoped<AccessTokenFactory>();
        services.AddScoped<AuthTokenIssuer>();
        services.AddScoped<UserGrantsReader>();
        services.AddScoped<ISignInService, SignInService>();
        services.AddScoped<ITokenRefreshService, TokenRefreshService>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<IAccountProfileReader, AccountProfileReader>();

        services.AddScoped<ISessionValidator, SessionValidator>();
        services.AddScoped<ISessionReader, SessionReader>();
        services.AddScoped<ISessionTerminator, SessionTerminator>();

        services.AddScoped<IUserReader, UserReader>();
        services.AddScoped<IUserCreator, UserCreator>();
        services.AddScoped<SuperAdminGuard>();
        services.AddScoped<IUserRoleAssigner, UserRoleAssigner>();
        services.AddScoped<IOrganizationRoleAssigner, OrganizationRoleAssigner>();
        services.AddScoped<IUserStatusChanger, UserStatusChanger>();
        services.AddScoped<IUserProfileEditor, UserProfileEditor>();
        services.AddScoped<IUserDirectory, UserDirectory>();

        services.AddScoped<RoleFinder>();
        services.AddScoped<IRoleReader, RoleReader>();
        services.AddScoped<IRoleWriter, RoleWriter>();

        services.AddTokenAuthentication();
        services.AddAuthorization(PermissionPolicies.Register);
        return services;
    }

    public static async Task MigrateAsync(IServiceProvider services, CancellationToken ct) =>
        await services.GetRequiredService<IdentityModuleDbContext>().Database.MigrateAsync(ct);

    public static Task SeedAsync(IServiceProvider services, CancellationToken ct) =>
        services.GetRequiredService<IdentitySeeder>().SeedAsync(ct);
}

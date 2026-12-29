using BusinessSquare.BuildingBlocks.Domain;
using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Identity.Domain;
using BusinessSquare.Shared.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Identity.Infrastructure.Persistence;

public sealed class IdentityModuleDbContext(DbContextOptions<IdentityModuleDbContext> options)
    : IdentityDbContext<User, Role, Guid, IdentityUserClaim<Guid>, UserRole, IdentityUserLogin<Guid>, IdentityRoleClaim<Guid>, IdentityUserToken<Guid>>(options)
{
    public const string Schema = "identity";

    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<OrganizationRole> OrganizationRoles => Set<OrganizationRole>();
    public DbSet<UserSession> Sessions => Set<UserSession>();
    public DbSet<UserRefreshToken> RefreshTokens => Set<UserRefreshToken>();
    public DbSet<UserAuditHistory> AuditHistory => Set<UserAuditHistory>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema(Schema);

        builder.Entity<User>(b =>
        {
            b.ToTable("Users");
            b.Property(x => x.Id).ValueGeneratedNever();
            b.Property(x => x.FullName).HasMaxLength(200);
            b.Property(x => x.PhoneNumber).HasMaxLength(30);
            b.Property(x => x.PreferredLanguage).HasMaxLength(2);
            b.Property(x => x.AccountStatus).HasEnumText();
            b.Property(x => x.LastStatusReason).HasMaxLength(500);
            b.HasIndex(x => x.NormalizedEmail).HasDatabaseName("EmailIndex").IsUnique();
        });
        builder.Entity<Role>(b =>
        {
            b.ToTable("Roles");
            b.Property(x => x.Id).ValueGeneratedNever();
        });
        builder.Entity<UserRole>(b =>
        {
            b.ToTable("UserRoles");
            b.HasOne(x => x.User).WithMany(x => x.UserRoles).HasForeignKey(x => x.UserId);
            b.HasOne(x => x.Role).WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
        });
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");

        builder.Entity<Permission>(b =>
        {
            b.HasKey(x => x.Code);
            b.Property(x => x.Code).HasMaxLength(100);
            b.Property(x => x.Module).HasMaxLength(50);
        });
        builder.Entity<OrganizationRole>(b =>
        {
            b.ToTable("OrganizationRoles");
            b.Property(x => x.Id).ValueGeneratedNever();
            b.HasOne(x => x.User).WithMany(x => x.OrganizationRoles).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            b.HasOne(x => x.Role).WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
            b.HasIndex(x => new { x.UserId, x.OrganizationId, x.RoleId }).IsUnique();
            b.HasIndex(x => x.OrganizationId);
        });
        builder.Entity<UserSession>(b =>
        {
            b.ToTable("UserSessions");
            b.Property(x => x.Id).ValueGeneratedNever();
            b.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            b.Property(x => x.TerminationReason).HasConversion<string>().HasMaxLength(40);
            b.Property(x => x.IpAddress).HasMaxLength(64);
            b.Property(x => x.UserAgent).HasMaxLength(300);
        });
        builder.Entity<UserRefreshToken>(b =>
        {
            b.ToTable("UserRefreshTokens");
            b.Property(x => x.Id).ValueGeneratedNever();
            b.Property(x => x.TokenHash).HasMaxLength(64);
            b.HasIndex(x => x.TokenHash).IsUnique();
            b.HasOne(x => x.Session).WithMany().HasForeignKey(x => x.SessionId).OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<UserAuditHistory>(b =>
        {
            b.ToTable("UserAuditHistory");
            b.Property(x => x.Id).ValueGeneratedNever();
            b.Property(x => x.Action).HasMaxLength(60);
            b.Property(x => x.Details).HasMaxLength(1000);
            b.HasIndex(x => new { x.UserId, x.OccurredAt });
        });
    }
}

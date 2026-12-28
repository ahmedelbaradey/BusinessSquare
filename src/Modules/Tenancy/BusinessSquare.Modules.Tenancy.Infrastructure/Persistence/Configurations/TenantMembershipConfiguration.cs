using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Tenancy.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BusinessSquare.Modules.Tenancy.Infrastructure.Persistence.Configurations;

internal sealed class TenantMembershipConfiguration : IEntityTypeConfiguration<TenantMembership>
{
    public void Configure(EntityTypeBuilder<TenantMembership> builder)
    {
        builder.ConfigureAudited();
        builder.Property(x => x.Role).HasEnumText();
        builder.HasIndex(x => new { x.TenantId, x.UserId }).IsUnique().HasFilter("\"IsDeleted\" = false");
        builder.HasIndex(x => x.UserId);
    }
}

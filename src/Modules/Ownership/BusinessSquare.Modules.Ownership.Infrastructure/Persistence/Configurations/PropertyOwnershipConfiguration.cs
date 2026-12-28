using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Ownership.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Persistence.Configurations;

internal sealed class PropertyOwnershipConfiguration : IEntityTypeConfiguration<PropertyOwnership>
{
    public void Configure(EntityTypeBuilder<PropertyOwnership> builder)
    {
        builder.ConfigureAudited();
        builder.Property(x => x.SharePercentage).HasPrecision(7, 4);
        builder.HasOne(x => x.Owner).WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.PropertyId);
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_PropertyOwnership_Share", "\"SharePercentage\" > 0 AND \"SharePercentage\" <= 100");
            t.HasCheckConstraint("CK_PropertyOwnership_Period", "\"EffectiveTo\" IS NULL OR \"EffectiveTo\" >= \"EffectiveFrom\"");
        });
    }
}

using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Persistence.Configurations;

internal sealed class UnitMediaConfiguration : IEntityTypeConfiguration<UnitMedia>
{
    public void Configure(EntityTypeBuilder<UnitMedia> builder)
    {
        builder.ConfigureAudited();
        builder.Property(x => x.Kind).HasEnumText();
        builder.Property(x => x.StorageKey).HasMaxLength(200);
        builder.Property(x => x.FileName).HasMaxLength(200);
        builder.Property(x => x.ContentType).HasMaxLength(100);
    }
}

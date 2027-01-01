using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Inventory.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BusinessSquare.Modules.Inventory.Infrastructure.Persistence.Configurations;

internal sealed class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ConfigureAudited();
        builder.Property(x => x.Code).HasMaxLength(30);
        builder.Property(x => x.Type).HasEnumText();
        builder.PrimitiveCollection(x => x.DeliveryLevels).ElementType().HasConversion<string>();
        builder.Property(x => x.AreaSqm).HasPrecision(10, 2);
        builder.Property(x => x.NameAr).HasMaxLength(200);
        builder.Property(x => x.NameEn).HasMaxLength(200);
        builder.Property(x => x.DescriptionAr).HasMaxLength(4000);
        builder.Property(x => x.DescriptionEn).HasMaxLength(4000);
        builder.Property(x => x.PhysicalStatus).HasEnumText();
        builder.Property(x => x.AvailabilityStatus).HasEnumText();
        builder.Property(x => x.BlockReason).HasMaxLength(Unit.MaxBlockReason);
        builder.Property(x => x.CommercialStatus).HasEnumText();
        builder.Property(x => x.PublicationStatus).HasEnumText();

        // The status invariants again, so no script or future code path can store a contradiction.
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_Units_Area", "\"AreaSqm\" > 0");
            t.HasCheckConstraint("CK_Units_TakenIsOpen", "\"CommercialStatus\" = 'Vacant' OR \"AvailabilityStatus\" = 'Open'");
            t.HasCheckConstraint("CK_Units_BlockIsExplained",
                "(\"AvailabilityStatus\" = 'Blocked') = (\"BlockReason\" IS NOT NULL) AND (\"BlockReason\" IS NULL) = (\"BlockedUntil\" IS NULL)");
            t.HasCheckConstraint("CK_Units_PublishedIsLettable",
                "\"PublicationStatus\" <> 'Published' OR (\"PhysicalStatus\" = 'Ready' AND \"AvailabilityStatus\" = 'Open' AND \"CommercialStatus\" = 'Vacant')");
        });

        builder.HasIndex(x => new { x.PropertyId, x.Code }).IsUnique().HasFilter("\"IsDeleted\" = false");
        builder.HasIndex(x => new { x.OperatorOrganizationId, x.AvailabilityStatus });
        builder.HasIndex(x => x.BuildingId);
        builder.HasIndex(x => x.FloorId);
        builder.HasMany(x => x.Media).WithOne(x => x.Unit).HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict);
    }
}

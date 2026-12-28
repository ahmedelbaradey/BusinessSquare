using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Ownership.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BusinessSquare.Modules.Ownership.Infrastructure.Persistence.Configurations;

internal sealed class OwnershipAgreementConfiguration : IEntityTypeConfiguration<OwnershipAgreement>
{
    public void Configure(EntityTypeBuilder<OwnershipAgreement> builder)
    {
        builder.ConfigureAudited();
        builder.Property(x => x.Type).HasEnumText();
        builder.Property(x => x.Status).HasEnumText();
        builder.Property(x => x.ReferenceNumber).HasMaxLength(50);
        builder.HasOne(x => x.Owner).WithMany().HasForeignKey(x => x.OwnerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.PropertyId);
        builder.HasIndex(x => new { x.OperatorOrganizationId, x.ReferenceNumber }).IsUnique().HasFilter("\"IsDeleted\" = false");
    }
}

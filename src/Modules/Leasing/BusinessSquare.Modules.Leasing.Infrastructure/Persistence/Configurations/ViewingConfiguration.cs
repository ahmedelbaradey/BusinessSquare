using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Leasing.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Configurations;

internal sealed class ViewingConfiguration : IEntityTypeConfiguration<Viewing>
{
    public void Configure(EntityTypeBuilder<Viewing> builder)
    {
        builder.ConfigureAudited();
        builder.Property(x => x.Status).HasEnumText();
        builder.Property(x => x.Outcome).HasConversion<string>().HasMaxLength(40);
        builder.HasOne<Lead>().WithMany().HasForeignKey(x => x.LeadId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.OrganizationId, x.StartsAt });
        builder.HasIndex(x => new { x.EmployeeId, x.StartsAt });
    }
}

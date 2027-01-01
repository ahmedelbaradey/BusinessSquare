using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Leasing.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Configurations;

internal sealed class LeadConfiguration : IEntityTypeConfiguration<Lead>
{
    public void Configure(EntityTypeBuilder<Lead> builder)
    {
        builder.ConfigureAudited();
        builder.Property(x => x.Reference).HasMaxLength(20);
        builder.Property(x => x.Name).HasMaxLength(200);
        builder.Property(x => x.Phone).HasMaxLength(PhoneNumber.MaxLength);
        builder.Property(x => x.Email).HasMaxLength(256);
        builder.Property(x => x.Company).HasMaxLength(200);
        builder.Property(x => x.UnitCode).HasMaxLength(30);
        builder.Property(x => x.City).HasMaxLength(100);
        builder.Property(x => x.AreaSqm).HasPrecision(10, 2);
        builder.Property(x => x.DeliveryLevel).HasConversion<string>().HasMaxLength(40);
        builder.Property(x => x.ContactBy).HasEnumText();
        builder.Property(x => x.Notes).HasMaxLength(2000);
        builder.Property(x => x.Source).HasEnumText();
        builder.Property(x => x.Language).HasMaxLength(5);
        builder.Property(x => x.Page).HasMaxLength(500);
        builder.Property(x => x.UtmSource).HasMaxLength(200);
        builder.Property(x => x.UtmMedium).HasMaxLength(200);
        builder.Property(x => x.UtmCampaign).HasMaxLength(200);

        builder.ToTable(t => t.HasCheckConstraint("CK_Leads_WholeUnitOrNone",
            "(\"UnitId\" IS NULL) = (\"UnitCode\" IS NULL) AND (\"UnitId\" IS NULL) = (\"PropertyId\" IS NULL)"));
        builder.HasIndex(x => x.SubmissionId).IsUnique();
        builder.HasIndex(x => x.Reference).IsUnique();
        builder.HasIndex(x => new { x.OrganizationId, x.CreatedAt });
        builder.HasIndex(x => new { x.EmployeeId, x.CreatedAt });
        builder.HasOne<LeadDelivery>().WithOne().HasForeignKey<LeadDelivery>(x => x.LeadId).OnDelete(DeleteBehavior.Restrict);
    }
}

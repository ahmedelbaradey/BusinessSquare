using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using BusinessSquare.Modules.Leasing.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BusinessSquare.Modules.Leasing.Infrastructure.Persistence.Configurations;

internal sealed class LeadDeliveryConfiguration : IEntityTypeConfiguration<LeadDelivery>
{
    public void Configure(EntityTypeBuilder<LeadDelivery> builder)
    {
        builder.HasKey(x => x.LeadId);
        builder.Property(x => x.LeadId).ValueGeneratedNever();
        builder.Property(x => x.Status).HasEnumText();
        builder.Property(x => x.Problem).HasConversion<string>().HasMaxLength(40);
        foreach (var id in new[] { nameof(LeadDelivery.ContactId), nameof(LeadDelivery.DealId), nameof(LeadDelivery.PhoneContactId), nameof(LeadDelivery.EmailContactId) })
            builder.Property(id).HasMaxLength(100);
        builder.HasIndex(x => x.NextTryAt).HasFilter("\"NextTryAt\" IS NOT NULL");
        builder.HasIndex(x => x.DealId);
    }
}

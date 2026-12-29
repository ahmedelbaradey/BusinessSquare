using BusinessSquare.BuildingBlocks.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BusinessSquare.Modules.Leasing.Infrastructure.StandInCrm;

/// <summary>
/// The stand-in's own records, in a schema of their own and saved in transactions of their own, as a separate system's would be.
/// Everything here can be deleted once HubSpot is connected.
/// </summary>
internal sealed class StandInCrmDbContext(DbContextOptions<StandInCrmDbContext> options) : DbContext(options)
{
    public const string Schema = "crm_stand_in";

    public DbSet<StandInContact> Contacts => Set<StandInContact>();
    public DbSet<StandInDeal> Deals => Set<StandInDeal>();
    public DbSet<StandInActivity> Activities => Set<StandInActivity>();
    public DbSet<StandInViewing> Viewings => Set<StandInViewing>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.Entity<StandInContact>(b =>
        {
            b.HasIndex(x => x.Phone).IsUnique();
            b.HasIndex(x => x.Email).IsUnique();
        });
        modelBuilder.Entity<StandInDeal>(b =>
        {
            b.Property(x => x.Stage).HasEnumText();
            b.HasOne<StandInContact>().WithMany().HasForeignKey(x => x.ContactId);
        });
        modelBuilder.Entity<StandInActivity>(b =>
        {
            b.HasKey(x => x.Reference);
            b.Property(x => x.Request).HasColumnType("jsonb");
            b.HasOne<StandInDeal>().WithMany().HasForeignKey(x => x.DealId);
        });
        modelBuilder.Entity<StandInViewing>(b =>
        {
            b.Property(x => x.Id).ValueGeneratedNever();
            b.Property(x => x.Status).HasEnumText();
            b.Property(x => x.Outcome).HasConversion<string>().HasMaxLength(40);
            b.HasOne<StandInDeal>().WithMany().HasForeignKey(x => x.DealId);
        });
    }
}

using BusinessSquare.BuildingBlocks.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BusinessSquare.BuildingBlocks.Infrastructure.Persistence;

public static class EntityTypeBuilderExtensions
{
    /// <summary>Key, concurrency token and soft-delete filter shared by every business record.</summary>
    public static void ConfigureAudited<T>(this EntityTypeBuilder<T> builder) where T : AuditedEntity
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.Version).IsRowVersion();
        builder.HasQueryFilter(ModuleDbContext.SoftDeleteFilter, x => !x.IsDeleted);
    }

    public static PropertyBuilder<TEnum> HasEnumText<TEnum>(this PropertyBuilder<TEnum> builder) where TEnum : struct, Enum =>
        builder.HasConversion<string>().HasMaxLength(40);
}

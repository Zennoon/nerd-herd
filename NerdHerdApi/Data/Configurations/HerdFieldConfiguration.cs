using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class HerdFieldConfiguration : IEntityTypeConfiguration<HerdField>
{
    public void Configure(EntityTypeBuilder<HerdField> builder)
    {
        builder.ToTable("herd_fields");

        builder.HasKey(herdField => new { herdField.HerdId, herdField.FieldId });
        builder.HasIndex(herdField => herdField.FieldId);
        builder.Property(HerdField => HerdField.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(HerdField => HerdField.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.Property(HerdField => HerdField.CreatedAt).HasColumnName("created_at");
        builder.Property(HerdField => HerdField.UpdatedAt).HasColumnName("updated_at");
        builder.Property(HerdField => HerdField.HerdId).HasColumnName("herd_id");
        builder.Property(HerdField => HerdField.FieldId).HasColumnName("field_id");
    }
}
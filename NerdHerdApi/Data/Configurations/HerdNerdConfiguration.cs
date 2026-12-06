using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class HerdNerdConfiguration : IEntityTypeConfiguration<HerdNerd>
{
    public void Configure(EntityTypeBuilder<HerdNerd> builder)
    {
        builder.ToTable("herd_nerds");

        builder.HasKey(herdNerd => new { herdNerd.NerdId, herdNerd.HerdId });
        builder.HasIndex(herdNerd => herdNerd.HerdId);
        builder.Property(herdNerd => herdNerd.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(herdNerd => herdNerd.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.Property(herdNerd => herdNerd.NerdId).HasColumnName("nerd_id");
        builder.Property(herdNerd => herdNerd.HerdId).HasColumnName("herd_id");
        builder.Property(herdNerd => herdNerd.CreatedAt).HasColumnName("created_at");
        builder.Property(herdNerd => herdNerd.UpdatedAt).HasColumnName("updated_at");
        builder.Property(herdNerd => herdNerd.Role).HasColumnName("role");
    }
}

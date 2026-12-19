using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class RoleDemotionConfiguration : IEntityTypeConfiguration<RoleDemotion>
{
    public void Configure(EntityTypeBuilder<RoleDemotion> builder)
    {
        builder.ToTable("role_demotions");

        builder.HasIndex(roleDemotion => roleDemotion.NerdId);
        builder.HasIndex(roleDemotion => roleDemotion.HerdId);

        builder
            .HasOne(roleDemotion => roleDemotion.HerdNerd)
            .WithMany()
            .HasForeignKey(roleDemotion => new { roleDemotion.NerdId, roleDemotion.HerdId });

        builder
            .HasOne(roleDemotion => roleDemotion.Moderator)
            .WithMany()
            .HasForeignKey(roleDemotion => roleDemotion.ModeratorId);
        builder.Property(roleDemotion => roleDemotion.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(roleDemotion => roleDemotion.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.Property(roleDemotion => roleDemotion.Id).HasColumnName("id");
        builder.Property(roleDemotion => roleDemotion.CreatedAt).HasColumnName("created_at");
        builder.Property(roleDemotion => roleDemotion.UpdatedAt).HasColumnName("updated_at");
        builder.Property(roleDemotion => roleDemotion.NerdId).HasColumnName("nerd_id");
        builder.Property(roleDemotion => roleDemotion.HerdId).HasColumnName("herd_id");
        builder.Property(roleDemotion => roleDemotion.ModeratorId).HasColumnName("moderator_id");
        builder.Property(roleDemotion => roleDemotion.IsDisabled).HasColumnName("is_disabled");
    }
}

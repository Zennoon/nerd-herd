using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class RoleDemotionConfiguration : IEntityTypeConfiguration<RoleDemotion>
{
    public void Configure(EntityTypeBuilder<RoleDemotion> builder)
    {
        builder.ToTable("role_demotions");

        builder.HasKey(roleDemotion => new { roleDemotion.HerdNerdId, roleDemotion.ModeratorId });
        builder
            .HasOne(roleDemotion => roleDemotion.Moderator)
            .WithMany()
            .HasForeignKey(roleDemotion => roleDemotion.ModeratorId);
        builder.Property(roleDemotion => roleDemotion.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(roleDemotion => roleDemotion.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.Property(roleDemotion => roleDemotion.CreatedAt).HasColumnName("created_at");
        builder.Property(roleDemotion => roleDemotion.UpdatedAt).HasColumnName("updated_at");
        builder.Property(roleDemotion => roleDemotion.HerdNerdId).HasColumnName("herd_nerd_id");
        builder.Property(roleDemotion => roleDemotion.ModeratorId).HasColumnName("moderator_id");
    }
}

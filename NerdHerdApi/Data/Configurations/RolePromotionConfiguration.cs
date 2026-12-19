using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class RolePromotionConfiguration : IEntityTypeConfiguration<RolePromotion>
{
    public void Configure(EntityTypeBuilder<RolePromotion> builder)
    {
        builder.ToTable("role_promotions");

        builder.HasIndex(rolePromotion => rolePromotion.NerdId);
        builder.HasIndex(rolePromotion => rolePromotion.HerdId);

        builder
            .HasOne(rolePromotion => rolePromotion.HerdNerd)
            .WithMany()
            .HasForeignKey(rolePromotion => new { rolePromotion.NerdId, rolePromotion.HerdId });

        builder
            .HasOne(rolePromotion => rolePromotion.Moderator)
            .WithMany()
            .HasForeignKey(rolePromotion => rolePromotion.ModeratorId);
        builder.Property(rolePromotion => rolePromotion.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(rolePromotion => rolePromotion.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.Property(rolePromotion => rolePromotion.Id).HasColumnName("id");
        builder.Property(rolePromotion => rolePromotion.CreatedAt).HasColumnName("created_at");
        builder.Property(rolePromotion => rolePromotion.UpdatedAt).HasColumnName("updated_at");
        builder.Property(rolePromotion => rolePromotion.NerdId).HasColumnName("nerd_id");
        builder.Property(rolePromotion => rolePromotion.HerdId).HasColumnName("herd_id");
        builder.Property(rolePromotion => rolePromotion.ModeratorId).HasColumnName("moderator_id");
        builder.Property(rolePromotion => rolePromotion.IsDisabled).HasColumnName("is_disabled");
    }
}

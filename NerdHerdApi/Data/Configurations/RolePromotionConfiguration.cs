using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class RolePromotionConfiguration : IEntityTypeConfiguration<RolePromotion>
{
    public void Configure(EntityTypeBuilder<RolePromotion> builder)
    {
        builder.ToTable("role_promotions");

        builder.HasKey(rolePromotion => new { rolePromotion.HerdNerdId, rolePromotion.ModeratorId });
        builder
            .HasOne(rolePromotion => rolePromotion.Moderator)
            .WithMany()
            .HasForeignKey(rolePromotion => rolePromotion.ModeratorId);
        builder.Property(rolePromotion => rolePromotion.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(rolePromotion => rolePromotion.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.Property(rolePromotion => rolePromotion.CreatedAt).HasColumnName("created_at");
        builder.Property(rolePromotion => rolePromotion.UpdatedAt).HasColumnName("updated_at");
        builder.Property(rolePromotion => rolePromotion.HerdNerdId).HasColumnName("herd_nerd_id");
        builder.Property(rolePromotion => rolePromotion.ModeratorId).HasColumnName("moderator_id");
    }
}

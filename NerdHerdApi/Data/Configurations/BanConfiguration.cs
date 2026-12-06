using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class BanConfiguration : IEntityTypeConfiguration<Ban>
{
    public void Configure(EntityTypeBuilder<Ban> builder)
    {
        builder.ToTable("bans");

        builder.HasIndex(ban => ban.NerdId);
        builder.HasIndex(ban => ban.HerdId);
        builder.Property(ban => ban.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(ban => ban.UpdatedAt).HasDefaultValueSql("NOW()");
        builder.HasOne(ban => ban.Moderator).WithMany().HasForeignKey(ban => ban.ModeratorId);
        builder.HasOne(ban => ban.HerdNerd).WithMany(herdNerd => herdNerd.Bans).HasForeignKey(ban => new { ban.NerdId, ban.HerdId });

        builder.Property(ban => ban.Id).HasColumnName("id");
        builder.Property(ban => ban.CreatedAt).HasColumnName("created_at");
        builder.Property(ban => ban.UpdatedAt).HasColumnName("updated_at");
        builder.Property(ban => ban.Reason).HasColumnName("reason");
        builder.Property(ban => ban.BanDuration).HasColumnName("ban_duration");
        builder.Property(ban => ban.NerdId).HasColumnName("nerd_id");
        builder.Property(ban => ban.HerdId).HasColumnName("herd_id");
        builder.Property(ban => ban.ModeratorId).HasColumnName("moderator_id");
    }
}

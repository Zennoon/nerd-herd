using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class InsightReactionConfiguration : IEntityTypeConfiguration<InsightReaction>
{
    public void Configure(EntityTypeBuilder<InsightReaction> builder)
    {
        builder.ToTable("insight_reactions");

        builder.HasKey(insightReaction => new
        {
            insightReaction.NerdId,
            insightReaction.InsightId,
        });
        builder.HasIndex(insightReaction => insightReaction.InsightId);
        builder.Property(insightReaction => insightReaction.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(insightReaction => insightReaction.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.Property(insightReaction => insightReaction.CreatedAt).HasColumnName("created_at");
        builder.Property(insightReaction => insightReaction.UpdatedAt).HasColumnName("updated_at");
        builder.Property(insightReaction => insightReaction.Reaction).HasColumnName("reaction");
        builder.Property(insightReaction => insightReaction.NerdId).HasColumnName("nerd_id");
        builder.Property(insightReaction => insightReaction.InsightId).HasColumnName("insight_id");
    }
}

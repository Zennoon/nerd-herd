using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class InsightTopicConfiguration : IEntityTypeConfiguration<InsightTopic>
{
    public void Configure(EntityTypeBuilder<InsightTopic> builder)
    {
        builder.ToTable("insight_topics");

        builder.HasKey(insightTopic => new { insightTopic.InsightId, insightTopic.TopicId });
        builder.HasIndex(insightTopic => insightTopic.TopicId);
        builder.Property(insightTopic => insightTopic.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(insightTopic => insightTopic.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.Property(insightTopic => insightTopic.CreatedAt).HasColumnName("created_at");
        builder.Property(insightTopic => insightTopic.UpdatedAt).HasColumnName("updated_at");
        builder.Property(insightTopic => insightTopic.InsightId).HasColumnName("insight_id");
        builder.Property(insightTopic => insightTopic.TopicId).HasColumnName("topic_id");
    }
}

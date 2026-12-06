using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class InsightConfiguration : IEntityTypeConfiguration<Insight>
{
    public void Configure(EntityTypeBuilder<Insight> builder)
    {
        builder.ToTable("insights");

        builder.Property(insight => insight.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(insight => insight.UpdatedAt).HasDefaultValueSql("NOW()");
        builder.Property(insight => insight.Title).HasMaxLength(192);
        builder.Property(insight => insight.Text).HasMaxLength(4096);
        builder.Property(insight => insight.RemovedReason).HasMaxLength(512);
        builder.Property(insight => insight.Embedding).HasColumnType("vector(1536)");
        builder
            .HasIndex(insight => insight.Embedding)
            .HasMethod("hnsw")
            .HasOperators("vector_cosine_ops");

        builder.Property(insight => insight.Id).HasColumnName("id");
        builder.Property(insight => insight.CreatedAt).HasColumnName("created_at");
        builder.Property(insight => insight.UpdatedAt).HasColumnName("updated_at");
        builder.Property(insight => insight.Title).HasColumnName("title");
        builder.Property(insight => insight.Text).HasColumnName("text");
        builder.Property(insight => insight.Embedding).HasColumnName("embedding");
        builder.Property(insight => insight.UploadedImageUrl).HasColumnName("uploaded_image_url");
        builder.Property(insight => insight.IsEdited).HasColumnName("is_edited");
        builder.Property(insight => insight.IsNSFW).HasColumnName("is_nsfw");
        builder.Property(insight => insight.IsAutoFlaggedNSFW).HasColumnName("is_autoflagged_nsfw");
        builder
            .Property(insight => insight.NSFWConfidenceScore)
            .HasColumnName("nsfw_confidence_score");
        builder.Property(insight => insight.Status).HasColumnName("status");
        builder.Property(insight => insight.RemovedReason).HasColumnName("removed_reason");
        builder.Property(insight => insight.RemovedAt).HasColumnName("removed_at");
        builder.Property(insight => insight.NerdId).HasColumnName("nerd_id");
        builder.Property(insight => insight.HerdId).HasColumnName("herd_id");
    }
}

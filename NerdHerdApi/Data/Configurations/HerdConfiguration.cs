using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class HerdConfiguration : IEntityTypeConfiguration<Herd>
{
    public void Configure(EntityTypeBuilder<Herd> builder)
    {
        builder.ToTable("herds");

        builder.Property(herd => herd.Name).UseCollation("case_insensitive");
        builder.HasIndex(herd => herd.Name).IsUnique();
        builder.Property(herd => herd.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(herd => herd.UpdatedAt).HasDefaultValueSql("NOW()");
        builder.Property(herd => herd.Description).HasMaxLength(512);
        builder.Property(herd => herd.Embedding).HasColumnType("vector(768)");
        builder
            .HasIndex(herd => herd.Embedding)
            .HasMethod("hnsw")
            .HasOperators("vector_cosine_ops");
        builder.Property(herd => herd.Rules).HasMaxLength(4096);

        builder.Property(herd => herd.Id).HasColumnName("id");
        builder.Property(herd => herd.CreatedAt).HasColumnName("created_at");
        builder.Property(herd => herd.UpdatedAt).HasColumnName("updated_at");
        builder.Property(herd => herd.Name).HasColumnName("name");
        builder.Property(herd => herd.Description).HasColumnName("description");
        builder.Property(herd => herd.Embedding).HasColumnName("embedding");
        builder.Property(herd => herd.Rules).HasColumnName("rules");
        builder.Property(herd => herd.AllowNSFW).HasColumnName("allow_nsfw");
        builder.Property(herd => herd.UploadedImageUrl).HasColumnName("uploaded_image_url");
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class NoteConfiguration : IEntityTypeConfiguration<Note>
{
    public void Configure(EntityTypeBuilder<Note> builder)
    {
        builder.ToTable("notes");

        builder.Property(note => note.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(note => note.UpdatedAt).HasDefaultValueSql("NOW()");
        builder.Property(note => note.Comment).HasMaxLength(2048);

        builder.Property(note => note.Id).HasColumnName("id");
        builder.Property(note => note.CreatedAt).HasColumnName("created_at");
        builder.Property(note => note.UpdatedAt).HasColumnName("updated_at");
        builder.Property(note => note.Comment).HasColumnName("comment");
        builder.Property(note => note.IsEdited).HasColumnName("is_edited");
        builder.Property(note => note.IsAutoFlaggedNSFW).HasColumnName("is_auto_flagged_nsfw");
        builder.Property(note => note.NSFWConfidenceScore).HasColumnName("nsfw_confidence_score");
        builder.Property(note => note.NerdId).HasColumnName("nerd_id");
        builder.Property(note => note.InsightId).HasColumnName("insight_id");
    }
}

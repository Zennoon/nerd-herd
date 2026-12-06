using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.Configurations;

public class NoteReactionConfiguration : IEntityTypeConfiguration<NoteReaction>
{
    public void Configure(EntityTypeBuilder<NoteReaction> builder)
    {
        builder.ToTable("note_reactions");

        builder.HasKey(noteReaction => new { noteReaction.NerdId, noteReaction.NoteId });
        builder.HasIndex(noteReaction => noteReaction.NoteId);
        builder.Property(noteReaction => noteReaction.CreatedAt).HasDefaultValueSql("NOW()");
        builder.Property(noteReaction => noteReaction.UpdatedAt).HasDefaultValueSql("NOW()");

        builder.Property(NoteReaction => NoteReaction.CreatedAt).HasColumnName("created_at");
        builder.Property(NoteReaction => NoteReaction.UpdatedAt).HasColumnName("updated_at");
        builder.Property(NoteReaction => NoteReaction.Reaction).HasColumnName("reaction");
        builder.Property(NoteReaction => NoteReaction.NerdId).HasColumnName("nerd_id");
        builder.Property(NoteReaction => NoteReaction.NoteId).HasColumnName("note_id");
    }
}
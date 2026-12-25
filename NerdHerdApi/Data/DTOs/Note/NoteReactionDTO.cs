using NerdHerdApi.Data.DTOs.Nerd;
using NerdHerdApi.Models;
using NerdHerdApi.Settings;

namespace NerdHerdApi.Data.DTOs.Note;

public class NoteReactionDTO(NoteReaction noteReaction, DefaultImagesSettings imagesSettings)
{
    public DateTime CreatedAt { get; set; } = noteReaction.CreatedAt;
    public Reaction Reaction { get; set; } = noteReaction.Reaction;
    public NerdDTO? Nerd { get; set; } = noteReaction.Nerd is null ? null : new(noteReaction.Nerd, imagesSettings);
    public NoteDTO? Note { get; set; } = new(noteReaction.Note, imagesSettings);
}
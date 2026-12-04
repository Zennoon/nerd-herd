namespace NerdHerdApi.Models;

public class NoteReaction
{
    public DateTime CreatedAt { get; set; }

    public required Reaction Reaction { get; set; }

    public required string NerdId { get; set; }
    public required Nerd Nerd { get; set; }

    public int NoteId { get; set; }
    public required Note Note { get; set; }
}
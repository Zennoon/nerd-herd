namespace NerdHerdApi.Models;

public class NoteReaction: IAuditable
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public required Reaction Reaction { get; set; }

    public string? NerdId { get; set; }
    public Nerd? Nerd { get; set; }

    public int NoteId { get; set; }
    public required Note Note { get; set; }
}
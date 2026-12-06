namespace NerdHerdApi.Models;

public class Note : IAuditable
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public required string Comment { get; set; }
    public bool IsEdited { get; set; } = false;
    public bool IsAutoFlaggedNSFW { get; set; } = false;
    public float NSFWConfidenceScore { get; set; }

    public string? NerdId { get; set; } = null!;
    public Nerd? Nerd { get; set; } = null!;

    public int InsightId { get; set; }
    public required Insight Insight { get; set; } = null!;

    public ICollection<NoteReaction> NoteReactions { get; set; } = [];
}

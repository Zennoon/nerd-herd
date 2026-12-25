using System.Linq.Expressions;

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

    public StatusEnum Status { get; set; }

    public string? RemovedReason { get; set; }
    public DateTime? RemovedAt { get; set; }

    public string? NerdId { get; set; } = null!;
    public Nerd? Nerd { get; set; } = null!;

    public int InsightId { get; set; }
    public Insight Insight { get; set; } = null!;

    public ICollection<NoteReaction> NoteReactions { get; set; } = [];

    public static Expression<Func<Note, int>> KudosCountExpr =>
        note => note.NoteReactions.Count(reaction => reaction.Reaction == Reaction.Kudos);
    public static Expression<Func<Note, int>> CritsCountExpr =>
        note => note.NoteReactions.Count(reaction => reaction.Reaction == Reaction.Crit);
}

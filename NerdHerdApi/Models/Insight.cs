using Pgvector;

namespace NerdHerdApi.Models;

public class Insight: IAuditable
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public required string Title { get; set; }
    public string? Text { get; set; }
    public Vector? Embedding { get; set; } = null!;
    public string? UploadedImageUrl { get; set; }

    public bool IsEdited { get; set; } = false;
    public bool IsNSFW { get; set; } = false;
    public bool IsAutoFlaggedNSFW { get; set; } = false;
    public float? NSFWConfidenceScore { get; set; }

    public InsightStatusEnum Status { get; set; }

    public string? RemovedReason { get; set; }
    public DateTime? RemovedAt { get; set; }

    public string? NerdId { get; set; }
    public Nerd? Nerd { get; set; }

    public int HerdId { get; set; }
    public Herd Herd { get; set; } = null!;

    public ICollection<Topic> Topics { get; set; } = [];
    public ICollection<Note> Notes { get; set; } = [];
    public ICollection<InsightReaction> InsightReactions { get; set; } = [];
}

public enum InsightStatusEnum
{
    Active,
    PendingModeration,
    RemovedByModerator,
    DeletedByNerd,
}

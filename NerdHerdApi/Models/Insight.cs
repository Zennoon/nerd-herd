namespace NerdHerdApi.Models;

public class Insight
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }

    public required string Title { get; set; }
    public string? Text { get; set; }
    public string? UploadedImageUrl { get; set; }

    public bool IsEdited { get; set; }
    public bool IsNSFW { get; set; }
    public bool IsAutoFlaggedNSFW { get; set; }
    public float? NSFWConfidenceScore { get; set; }

    public InsightStatusEnum Status { get; set; }

    public string? RemovedReason { get; set; }
    public DateTime? RemovedAt { get; set; }

    public string NerdId { get; set; } = null!;
    public Nerd Nerd { get; set; } = null!;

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

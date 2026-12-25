using System.Linq.Expressions;
using Pgvector;

namespace NerdHerdApi.Models;

public class Insight : IAuditable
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

    public StatusEnum Status { get; set; }

    public string? RemovedReason { get; set; }
    public DateTime? RemovedAt { get; set; }

    public string NerdId { get; set; } = null!;
    public Nerd Nerd { get; set; } = null!;

    public int HerdId { get; set; }
    public Herd Herd { get; set; } = null!;

    public ICollection<InsightTopic> InsightTopics { get; set; } = [];
    public ICollection<Note> Notes { get; set; } = [];
    public ICollection<InsightReaction> InsightReactions { get; set; } = [];

    public static Expression<Func<Insight, int>> KudosCountExpr =>
        insight => insight.InsightReactions.Count(reaction => reaction.Reaction == Reaction.Kudos);
    public static Expression<Func<Insight, int>> CritsCountExpr =>
        insight => insight.InsightReactions.Count(reaction => reaction.Reaction == Reaction.Crit);

    public string ToEmbeddingText()
    {
        var topicsText = string.Join(
            ", ",
            InsightTopics.Select(insightTopic => insightTopic.Topic.Name)
        );

        return $"""
                Title: {Title},
                Text: {Text},
                Topics: {topicsText}
            """;
    }
}

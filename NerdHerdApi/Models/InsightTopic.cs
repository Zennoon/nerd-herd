namespace NerdHerdApi.Models;

public class InsightTopic: IAuditable
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public int InsightId { get; set; }
    public Insight Insight { get; set; } = null!;

    public int TopicId { get; set; }
    public Topic Topic { get; set; } = null!;
}
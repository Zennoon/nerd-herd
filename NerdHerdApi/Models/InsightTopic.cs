namespace NerdHerdApi.Models;

public class InsightTopic: IAuditable
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public int InsightId { get; set; }
    public required Insight Insight { get; set; }

    public int TopicId { get; set; }
    public required Topic Topic { get; set; }
}
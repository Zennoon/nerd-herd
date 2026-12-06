namespace NerdHerdApi.Models;

public class InsightReaction: IAuditable
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public required Reaction Reaction { get; set; }

    public string? NerdId { get; set; }
    public Nerd? Nerd { get; set; }

    public int InsightId { get; set; }
    public required Insight Insight { get; set; }
}
namespace NerdHerdApi.Models;

public class InsightReaction
{
    public DateTime CreatedAt { get; set; }

    public required Reaction Reaction { get; set; }

    public required string NerdId { get; set; }
    public required Nerd Nerd { get; set; }

    public int InsightId { get; set; }
    public required Insight Insight { get; set; }
}
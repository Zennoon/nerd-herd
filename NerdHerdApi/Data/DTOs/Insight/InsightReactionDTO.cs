using NerdHerdApi.Data.DTOs.Nerd;
using NerdHerdApi.Models;
using NerdHerdApi.Settings;

namespace NerdHerdApi.Data.DTOs.Insight;

public class InsightReactionDTO(InsightReaction insightReaction, DefaultImagesSettings imagesSettings)
{
    public DateTime CreatedAt { get; set; } = insightReaction.CreatedAt;
    public Reaction Reaction { get; set; } = insightReaction.Reaction;
    public NerdDTO? Nerd { get; set; } = insightReaction.Nerd is null ? null : new(insightReaction.Nerd, imagesSettings);
    public InsightDTO? Insight { get; set; } = new(insightReaction.Insight, imagesSettings);
}
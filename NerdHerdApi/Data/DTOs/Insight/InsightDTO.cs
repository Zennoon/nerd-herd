using LinqKit;
using NerdHerdApi.Data.DTOs.Herd;
using NerdHerdApi.Data.DTOs.Nerd;
using NerdHerdApi.Data.DTOs.Topic;
using NerdHerdApi.Models;
using NerdHerdApi.Settings;

namespace NerdHerdApi.Data.DTOs.Insight;

public class InsightDTO(Models.Insight insight, DefaultImagesSettings imagesSettings)
{
    public int Id { get; set; } = insight.Id;
    public DateTime CreatedAt { get; set; } = insight.CreatedAt;
    public string Title { get; set; } = insight.Title;
    public string? Text { get; set; } = insight.Text;
    public bool IsEdited { get; set; } = insight.IsEdited;
    public bool IsNSFW { get; set; } = insight.IsNSFW;
    public bool IsAutoFlaggedNSFW { get; set; } = insight.IsAutoFlaggedNSFW;
    public float? NSFWConfidenceScore { get; set; } = insight.NSFWConfidenceScore;
    public int Kudos { get; set; } = Models.Insight.KudosCountExpr.Invoke(insight);
    public int Crits { get; set; } = Models.Insight.CritsCountExpr.Invoke(insight);

    public StatusEnum Status { get; set; } = insight.Status;
    public string? RemovedReason { get; set; } = insight.RemovedReason;
    public DateTime? RemovedAt { get; set; } = insight.RemovedAt;
    public NerdDTO? Nerd { get; set; } =
        insight.Nerd is null ? null : new(insight.Nerd, imagesSettings);
    public HerdDTO Herd { get; set; } = new(insight.Herd, imagesSettings);
    public List<TopicDTO> Topics { get; set; } =
    [.. insight.InsightTopics.Select(insightTopic => new TopicDTO(insightTopic.Topic))];
}

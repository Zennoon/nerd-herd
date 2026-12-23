using NerdHerdApi.Data.DTOs.Herd;
using NerdHerdApi.Data.DTOs.Insight;

namespace NerdHerdApi.Data.DTOs.Moderation;

public class InsightHerdAlignmentRequestDTO(
    InsightCreationOrUpdateDTO insightDTO,
    HerdDTO herdDTO,
    List<string> similarHerdsNames
)
{
    public string InsightText { get; set; } = $"{insightDTO.Title} {insightDTO.Text}";
    public string HerdName { get; set; } = herdDTO.Name;
    public string HerdDescription { get; set; } = herdDTO.Description;
    public List<string> HerdTopics { get; set; } =
    [.. herdDTO.Fields.SelectMany(field => field.Topics.Select(topic => topic.Name))];
    public List<string> SimilarHerdsNames { get; set; } = similarHerdsNames;

    public MultipartFormDataContent ToMultipartContent()
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent(InsightText), "insight_text" },
            { new StringContent(HerdName), "herd_name" },
        };

        if (!string.IsNullOrWhiteSpace(HerdDescription))
            form.Add(new StringContent(HerdDescription), "herd_description");

        foreach (var topicName in HerdTopics)
        {
            form.Add(new StringContent(topicName), "herd_topics");
        }
        foreach (var herdName in SimilarHerdsNames)
        {
            form.Add(new StringContent(herdName), "similar_herds_names");
        }

        return form;
    }
}

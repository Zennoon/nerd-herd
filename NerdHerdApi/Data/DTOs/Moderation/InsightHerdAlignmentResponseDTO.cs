using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace NerdHerdApi.Data.DTOs.Moderation;

public class InsightHerdAlignmentResponseDTO
{
    [JsonPropertyName("reasoning")]
    public string reasoning { get; set; } = null!;

    [JsonPropertyName("is_aligned")]
    public bool IsAligned { get; set; }

    [JsonPropertyName("confidence_score")]
    public float ConfidenceScore { get; set; }

    [JsonPropertyName("suggested_group")]
    public string? SuggestedGroup { get; set; }

    [JsonPropertyName("assigned_tags")]
    public List<string> AssignedTags { get; set; } = null!;
}
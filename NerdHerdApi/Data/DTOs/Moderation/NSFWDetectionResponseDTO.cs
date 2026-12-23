using System.Text.Json;
using System.Text.Json.Serialization;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.DTOs.Moderation;

public class OmniResult
{
    [JsonPropertyName("is_flagged")]
    public bool IsFlagged { get; set; }

    [JsonPropertyName("categories")]
    public Dictionary<string, float> Categories { get; set; } = null!;
}

public class ClipResult
{
    [JsonPropertyName("is_flagged")]
    public bool IsFlagged { get; set; }

    [JsonPropertyName("labels")]
    public List<string> Labels { get; set; } = null!;
}

public class DetoxifyResult
{
    [JsonPropertyName("is_flagged")]
    public bool IsFlagged { get; set; }
    [JsonPropertyName("labels")]
    public List<JsonElement> Labels { get; set; } = null!;
}

public class NSFWDetectionResponseDTO
{
    [JsonPropertyName("omni")]
    public OmniResult OmniResult { get; set; } = null!;

    [JsonPropertyName("clip")]
    public ClipResult ClipResult { get; set; } = null!;

    [JsonPropertyName("detoxify")]
    public DetoxifyResult DetoxifyResult { get; set; } = null!;
}

public class NSFWDetectionInterpretationDTO
{
    public ModerationStatusEnum ModerationStatus { get; set; }
    public List<string> Labels { get; set; } = [];
}
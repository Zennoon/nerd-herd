using Pgvector;

namespace NerdHerdApi.Models;

public class Herd: IAuditable
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public required string Name { get; set; }
    public required string Description { get; set; }
    public Vector? Embedding { get; set; } = null!;
    public string? Rules { get; set; }
    public bool AllowNSFW { get; set; } = false;
    public string? UploadedImageUrl { get; set; }

    public ICollection<HerdNerd> HerdNerds { get; set; } = [];
    public ICollection<HerdField> HerdFields { get; set; } = [];
    public ICollection<Insight> Insights { get; set; } = [];


    public string ToEmbeddingText()
    {
        var fieldsText = string.Join(", ", HerdFields.Select(herdField => herdField.Field.Name));

        return $"""
            Name: {Name},
            Description: {Description},
            Fields: {fieldsText}
        """;
    }
}
using Pgvector;

namespace NerdHerdApi.Models;

public class Topic : IAuditable
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public required string Name { get; set; }
    public Vector? Embedding { get; set; } = null!;
    public int FieldId { get; set; }
    public Field Field { get; set; } = null!;
    public ICollection<Insight> Insights { get; set; } = [];
}

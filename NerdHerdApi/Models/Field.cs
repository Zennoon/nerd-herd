using Pgvector;

namespace NerdHerdApi.Models;

public class Field: IAuditable
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public required string Name { get; set; }
    public Vector? Embedding { get; set; } = null!;

    public int DomainId { get; set; }
    public Domain Domain { get; set; } = null!;

    public ICollection<Topic> Topics { get; set; } = [];
    public ICollection<HerdField> HerdFields { get; set; } = [];
}
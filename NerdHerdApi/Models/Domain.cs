namespace NerdHerdApi.Models;

public class Domain: IAuditable
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public required string Name { get; set; }

    public ICollection<Field> Fields { get; set; } = [];
}
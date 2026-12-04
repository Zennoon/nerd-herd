namespace NerdHerdApi.Models;

public class Topic
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int DomainId { get; set; }
    public Domain Domain { get; set; } = null!;
    public ICollection<Insight> Insights { get; set; } = [];
}
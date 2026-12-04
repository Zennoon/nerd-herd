namespace NerdHerdApi.Models;

public class Domain
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }

    public required string Name { get; set; }

    public ICollection<Topic> Topics { get; set; } = [];
    public ICollection<HerdDomain> HerdDomains { get; set; } = [];
}
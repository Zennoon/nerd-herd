namespace NerdHerdApi.Models;

public class Herd
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }

    public required string Name { get; set; }
    public required string Description { get; set; }
    public string? Rules { get; set; }
    public bool AllowNSFW { get; set; } = false;
    public string? UploadedImageUrl { get; set; }

    public ICollection<HerdNerd> HerdNerds { get; set; } = [];
    public ICollection<HerdDomain> HerdDomains { get; set; } = [];
    public ICollection<Insight> Insights { get; set; } = [];
}
namespace NerdHerdApi.Models;

public class HerdDomain
{
    public int HerdId { get; set; }
    public required Herd Herd { get; set; }

    public int DomainId { get; set; }
    public required Domain Domain { get; set; }
}
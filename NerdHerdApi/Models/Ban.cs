namespace NerdHerdApi.Models;

public class Ban: IAuditable
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public required string Reason { get; set; }
    public TimeRangeEnum BanDuration { get; set; } = TimeRangeEnum.Hour;

    public required string NerdId { get; set; }
    public int HerdId { get; set; }
    public required HerdNerd HerdNerd { get; set; }

    public string? ModeratorId { get; set; } = null!;
    public Nerd? Moderator { get; set; } = null!;


}
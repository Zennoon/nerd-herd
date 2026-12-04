namespace NerdHerdApi.Models;

public class Ban
{
    public DateTime CreatedAt { get; set; }

    public required string Reason { get; set; }
    public TimeRangeEnum BanDuration { get; set; } = TimeRangeEnum.Hour;

    public int HerdNerdId { get; set; }
    public required HerdNerd HerdNerd { get; set; }


}
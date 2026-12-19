namespace NerdHerdApi.Models;

public class Ban: IAuditable
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public required string Reason { get; set; }
    public TimeRangeEnum BanDuration { get; set; } = TimeRangeEnum.Hour;
    public bool IsDisabled { get; set; } = false;

    public string NerdId { get; set; } = null!;
    public int HerdId { get; set; }
    public HerdNerd HerdNerd { get; set; } = null!;

    public string? ModeratorId { get; set; } = null!;
    public Nerd? Moderator { get; set; } = null!;

    public DateTime GetExpirationDateTime()
    {
        return BanDuration switch
        {
            TimeRangeEnum.Hour => CreatedAt.AddHours(1),
            TimeRangeEnum.Day => CreatedAt.AddDays(1),
            TimeRangeEnum.Week => CreatedAt.AddDays(7),
            TimeRangeEnum.Month => CreatedAt.AddMonths(1),
            TimeRangeEnum.Year => CreatedAt.AddYears(1),
            TimeRangeEnum.AllTime => DateTime.MaxValue,
            _ => CreatedAt,
        };
    }

    public bool IsActive()
    {
        return !IsDisabled && GetExpirationDateTime() > DateTime.Now;
    }
}
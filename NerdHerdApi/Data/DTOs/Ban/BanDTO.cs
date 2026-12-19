using NerdHerdApi.Data.DTOs.Herd;
using NerdHerdApi.Data.DTOs.Nerd;
using NerdHerdApi.Models;
using NerdHerdApi.Settings;

namespace NerdHerdApi.Data.DTOs.Ban;

public class BanDTO(Models.Ban ban, DefaultImagesSettings imagesSettings)
{
    public int Id { get; set; } = ban.Id;
    public DateTime CreatedAt { get; set; } = ban.CreatedAt;
    public string Reason { get; set; } = ban.Reason;
    public TimeRangeEnum BanDuration { get; set; } = ban.BanDuration;
    public DateTime ExpirationDateTime { get; set; } = ban.GetExpirationDateTime();
    public bool IsDisabled { get; set; } = ban.IsDisabled;
    public bool IsActive { get; set; } = ban.IsActive();
    public HerdNerdDTO HerdNerd { get; set; } = new(ban.HerdNerd, imagesSettings);
    public NerdDTO? Moderator { get; set; } = ban.Moderator is null ? null : new(ban.Moderator, imagesSettings);
}
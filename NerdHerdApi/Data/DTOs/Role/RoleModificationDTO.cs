using NerdHerdApi.Data.DTOs.Herd;
using NerdHerdApi.Data.DTOs.Nerd;
using NerdHerdApi.Models;
using NerdHerdApi.Settings;

namespace NerdHerdApi.Data.DTOs.Role;

public class RolePromotionDTO(RolePromotion rolePromotion, DefaultImagesSettings imagesSettings)
{
    public int Id { get; set; } = rolePromotion.Id;
    public DateTime CreatedAt { get; set; } = rolePromotion.CreatedAt;
    public HerdNerdDTO Nerd { get; set; } = new(rolePromotion.HerdNerd, imagesSettings);
    public NerdDTO? Moderator { get; set; } = rolePromotion.Moderator is not null ? new(rolePromotion.Moderator, imagesSettings) : null;
}

public class RoleDemotionDTO(RoleDemotion roleDemotion, DefaultImagesSettings imagesSettings)
{
    public int Id { get; set; } = roleDemotion.Id;
    public DateTime CreatedAt { get; set; } = roleDemotion.CreatedAt;
    public string Reason { get; set; } = roleDemotion.Reason;
    public HerdNerdDTO Nerd { get; set; } = new(roleDemotion.HerdNerd, imagesSettings);
    public NerdDTO? Moderator { get; set; } = roleDemotion.Moderator is not null ? new(roleDemotion.Moderator, imagesSettings) : null;
}
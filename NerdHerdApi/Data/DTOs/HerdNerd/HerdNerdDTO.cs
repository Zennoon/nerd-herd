using NerdHerdApi.Data.DTOs.Ban;
using NerdHerdApi.Data.DTOs.Herd;
using NerdHerdApi.Data.DTOs.Nerd;
using NerdHerdApi.Models;
using NerdHerdApi.Settings;

namespace NerdHerdApi.Data.DTOs.HerdNerd;

public class HerdNerdDTO(Models.HerdNerd herdNerd, DefaultImagesSettings imagesSettings)
{
    public DateTime CreatedAt { get; set; } = herdNerd.CreatedAt;
    public RoleEnum Role { get; set; } = herdNerd.Role;
    public NerdDTO Nerd { get; set; } = new(herdNerd.Nerd, imagesSettings);
    public HerdDTO Herd { get; set; } = new(herdNerd.Herd, imagesSettings);
}
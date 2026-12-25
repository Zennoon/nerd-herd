using NerdHerdApi.Data.DTOs.Nerd;
using NerdHerdApi.Models;
using NerdHerdApi.Settings;

namespace NerdHerdApi.Data.DTOs.Herd;

public class HerdNerdDTO(Models.HerdNerd herdNerd, DefaultImagesSettings imagesSettings)
{
    public DateTime CreatedAt { get; set; }
    public NerdDTO Nerd { get; set; } = new(herdNerd.Nerd, imagesSettings);
    public HerdDTO Herd { get; set; } = new(herdNerd.Herd, imagesSettings);
    public RoleEnum Role { get; set; } = herdNerd.Role;
}

namespace NerdHerdApi.Models;

public class HerdNerd
{
    public DateTime CreatedAt { get; set; }

    public required RoleEnum Role { get; set; }

    public required string NerdId { get; set; }
    public required Nerd Nerd { get; set; }

    public int HerdId { get; set; }
    public required Herd Herd { get; set; }

    public Ban? Ban { get; set; }

    public ICollection<RolePromotion> RolePromotions { get; set; } = [];
    public ICollection<RoleDemotion> RoleDemotions { get; set; } = [];
}
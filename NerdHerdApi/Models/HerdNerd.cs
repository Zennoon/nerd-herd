namespace NerdHerdApi.Models;

public class HerdNerd: IAuditable
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public required RoleEnum Role { get; set; } = RoleEnum.Member;

    public required string NerdId { get; set; }
    public required Nerd Nerd { get; set; }

    public int HerdId { get; set; }
    public required Herd Herd { get; set; }

    public ICollection<Ban> Bans { get; set; } = [];
    public ICollection<RolePromotion> RolePromotions { get; set; } = [];
    public ICollection<RoleDemotion> RoleDemotions { get; set; } = [];
}
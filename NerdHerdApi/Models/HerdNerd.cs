namespace NerdHerdApi.Models;

public class HerdNerd: IAuditable
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public required RoleEnum Role { get; set; } = RoleEnum.Member;

    public required string NerdId { get; set; }
    public Nerd Nerd { get; set; } = null!;

    public int HerdId { get; set; }
    public Herd Herd { get; set; } = null!;

    public ICollection<Ban> Bans { get; set; } = [];
    public ICollection<RolePromotion> RolePromotions { get; set; } = [];
    public ICollection<RoleDemotion> RoleDemotions { get; set; } = [];
}
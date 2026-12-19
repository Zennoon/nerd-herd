namespace NerdHerdApi.Models;

public class RolePromotion: IAuditable
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public string NerdId { get; set; } = null!;
    public int HerdId { get; set; }
    public HerdNerd HerdNerd { get; set; } = null!;
    public bool IsDisabled { get; set; }

    public string? ModeratorId { get; set; } 
    public Nerd? Moderator { get; set; }
}
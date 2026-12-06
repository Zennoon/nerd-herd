namespace NerdHerdApi.Models;

public class RolePromotion: IAuditable
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public required int HerdNerdId { get; set; }
    public required HerdNerd HerdNerd { get; set; }

    public string? ModeratorId { get; set; } 
    public Nerd? Moderator { get; set; }
}
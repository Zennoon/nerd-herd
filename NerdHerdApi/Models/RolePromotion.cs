namespace NerdHerdApi.Models;

public class RolePromotion
{
    public required int HerdNerdId { get; set; }
    public required HerdNerd HerdNerd { get; set; }

    public required string ModeratorId { get; set; } 
    public required Nerd Moderator { get; set; }
}
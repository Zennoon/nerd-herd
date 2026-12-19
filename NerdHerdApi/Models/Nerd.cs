using Microsoft.AspNetCore.Identity;

namespace NerdHerdApi.Models;

public class Nerd : IdentityUser, IAuditable
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public GenderEnum Gender { get; set; } = GenderEnum.Unspecified;
    public string? UploadedAvatarUrl { get; set; }
    public string? DefaultAvatarName { get; set; }
    public NSFWDisplayEnum NSFWDisplay { get; set; } = NSFWDisplayEnum.Blur;

    public ICollection<HerdNerd> HerdNerds { get; set; } = [];
    public ICollection<Insight> Insights { get; set; } = [];
    public ICollection<InsightReaction> InsightReactions { get; set; } = [];
    public ICollection<Note> Notes { get; set; } = [];
    public ICollection<NoteReaction> NoteReactions { get; set; } = [];
    public ICollection<RolePromotion> RolePromotions { get; set; } = [];
    public ICollection<RoleDemotion> RoleDemotions { get; set; } = [];

}

public enum GenderEnum
{
    Male,
    Female,
    Unspecified,
}

public enum NSFWDisplayEnum
{
    Blur,
    Hide,
    Show,
}

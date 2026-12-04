using System.Diagnostics.CodeAnalysis;

namespace NerdHerdApi.Data.DTOs.Nerd;

public class NerdDTO
{
    public required string Email { get; set; }
    public required string Username { get; set; }
    public required string AvatarUrl { get; set; }

    [SetsRequiredMembers]
    public NerdDTO(string email, string username, string avatarUrl)
    {
        Email = email;
        Username = username;
        AvatarUrl = avatarUrl;
    }

    [SetsRequiredMembers]
    public NerdDTO(Models.Nerd nerd)
    {
        Email = nerd.Email!;
        Username = nerd.UserName!;
        AvatarUrl = nerd.UploadedAvatarUrl ?? "jhbj";
    }
}

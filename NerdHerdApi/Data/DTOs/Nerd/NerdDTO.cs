using System.Diagnostics.CodeAnalysis;
using NerdHerdApi.Settings;

namespace NerdHerdApi.Data.DTOs.Nerd;

public class NerdDTO
{
    public required string Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public required string Email { get; set; }
    public required string Username { get; set; }
    public required string AvatarUrl { get; set; }

    [SetsRequiredMembers]
    public NerdDTO(string id, DateTime createdAt, string email, string username, string avatarUrl)
    {
        Id = id;
        CreatedAt = createdAt;
        Email = email;
        Username = username;
        AvatarUrl = avatarUrl;
    }

    [SetsRequiredMembers]
    public NerdDTO(Models.Nerd nerd, DefaultImagesSettings imagesSettings)
    {
        Id = nerd.Id;
        CreatedAt = nerd.CreatedAt;
        Email = nerd.Email!;
        Username = nerd.UserName!;
        AvatarUrl = nerd.UploadedAvatarUrl ?? imagesSettings.GetAvatarUrl(nerd.DefaultAvatarName, nerd.Gender);
    }
}

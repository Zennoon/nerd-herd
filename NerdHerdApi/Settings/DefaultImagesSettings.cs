using NerdHerdApi.Models;

namespace NerdHerdApi.Settings;

public class DefaultImagesSettings
{
    private readonly string _cleanPath;
    private readonly string _defaultAvatarsFolder;
    private readonly string _defaultHerdImagesFolder;

    public readonly string defaultUnisexAvatar;
    public readonly string defaultMaleAvatar;
    public readonly string defaultFemaleAvatar;

    public DefaultImagesSettings(string? rootPath)
    {
        _cleanPath = (rootPath ?? "").Trim("/").TrimStart("wwwroot").Trim("/").ToString();
        _cleanPath = _cleanPath.Length > 0 ? "/" + _cleanPath : "";

        _defaultAvatarsFolder = string.Join("/", [_cleanPath, "default-avatars"]);
        _defaultHerdImagesFolder = string.Join("/", [_cleanPath, "default-herd-images"]);
        defaultUnisexAvatar = string.Join("/", [_defaultAvatarsFolder, "unisex-default.png"]);
        defaultMaleAvatar = string.Join("/", [_defaultAvatarsFolder, "male-default.png"]);
        defaultFemaleAvatar = string.Join("/", [_defaultAvatarsFolder, "female-default.png"]);
    }

    public List<string> GetAllDefaultAvatars()
    {
        var avatars = Directory
            .EnumerateFiles(_defaultAvatarsFolder)
            .Select(fullPath => Path.GetRelativePath(_cleanPath, fullPath).Replace("\\", "/"))
            .ToList();

        return avatars;
    }

    public List<string> GetMaleDefaultAvatars()
    {
        var maleAvatars = Directory
            .EnumerateFiles(_defaultAvatarsFolder)
            .Where(fullPath => Path.GetFileName(fullPath).StartsWith("male"))
            .Select(fullPath => Path.GetRelativePath(_cleanPath, fullPath).Replace("\\", "/"))
            .ToList();

        return maleAvatars;
    }

    public List<string> GetFemaleDefaultAvatars()
    {
        var femaleAvatars = Directory
            .EnumerateFiles(_defaultAvatarsFolder)
            .Where(fullPath => Path.GetFileName(fullPath).StartsWith("female"))
            .Select(fullPath => Path.GetRelativePath(_cleanPath, fullPath).Replace("\\", "/"))
            .ToList();

        return femaleAvatars;
    }

    public string GetAvatarUrl(string? avatarName, GenderEnum gender)
    {
        var matchingAvatars = Directory
            .EnumerateFiles(_defaultAvatarsFolder)
            .Where(fullPath =>
                string.Equals(
                    Path.GetFileName(fullPath),
                    avatarName,
                    StringComparison.OrdinalIgnoreCase
                )
            )
            .Select(fullPath => Path.GetRelativePath(_cleanPath, fullPath).Replace("\\", "/"))
            .ToList();

        if (matchingAvatars.Count > 0)
            return matchingAvatars.First();

        return gender switch
        {
            GenderEnum.Male => defaultMaleAvatar,
            GenderEnum.Female => defaultFemaleAvatar,
            GenderEnum.Unspecified => defaultUnisexAvatar,
            _ => defaultUnisexAvatar,
        };
    }

    public string GetHerdImageUrl(bool allowNSFW)
    {
        return allowNSFW switch
        {
            true => string.Join("/", [_defaultHerdImagesFolder, "herd-nsfw.png"]),
            _ => string.Join("/", [_defaultHerdImagesFolder, "herd-no-nsfw.png"]),
        };
    }
}

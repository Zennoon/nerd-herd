using System.ComponentModel.DataAnnotations;
using NerdHerdApi.Models;
using NerdHerdApi.Validation;

namespace NerdHerdApi.Data.DTOs.Nerd;

public class NerdUpdateDTO
{
    [Required(ErrorMessage = "A username is required.")]
    public required string Username { get; set; }

    [EnumDataType(enumType: typeof(GenderEnum))]
    public GenderEnum Gender { get; set; } = GenderEnum.Unspecified;

    [EnumDataType(enumType: typeof(NSFWDisplayEnum))]
    public NSFWDisplayEnum NSFWDisplay { get; set; } = NSFWDisplayEnum.Blur;

    [Image]
    [DataType(DataType.Upload)]
    public IFormFile? UploadedAvatar { get; set; }

    public string? DefaultAvatarName { get; set; }
}
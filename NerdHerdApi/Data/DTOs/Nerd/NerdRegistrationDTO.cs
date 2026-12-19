using System.ComponentModel.DataAnnotations;
using NerdHerdApi.Models;
using NerdHerdApi.Validation;

namespace NerdHerdApi.Data.DTOs.Nerd;

public class NerdRegistrationDTO
{
    [Required(ErrorMessage = "A valid email address is required.")]
    [EmailAddress]
    public required string Email { get; set; }

    [Required(ErrorMessage = "A username is required.")]
    public required string Username { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public required string Password { get; set; }

    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "The password and confirm password fields do not match.")]
    public required string ConfirmPassword { get; set; }

    [EnumDataType(enumType: typeof(GenderEnum))]
    public GenderEnum Gender { get; set; } = GenderEnum.Unspecified;

    [EnumDataType(enumType: typeof(NSFWDisplayEnum))]
    public NSFWDisplayEnum NSFWDisplay { get; set; } = NSFWDisplayEnum.Blur;

    [Image]
    [DataType(DataType.Upload)]
    public IFormFile? UploadedAvatar { get; set; }

    public string? DefaultAvatarName { get; set; }
}

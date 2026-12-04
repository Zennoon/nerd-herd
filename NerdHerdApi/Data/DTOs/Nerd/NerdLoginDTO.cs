using System.ComponentModel.DataAnnotations;

namespace NerdHerdApi.Data.DTOs.Nerd;

public class NerdLoginDTO(string email, string password)
{
    [Required(ErrorMessage = "Please provide a valid email address.")]
    [EmailAddress]
    public required string Email { get; set; } = email;

    [Required(ErrorMessage = "Password is required.")]
    [DataType(DataType.Password)]
    public required string Password { get; set; } = password;
}
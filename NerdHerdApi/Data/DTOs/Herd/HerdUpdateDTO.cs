using System.ComponentModel.DataAnnotations;
using NerdHerdApi.Validation;

namespace NerdHerdApi.Data.DTOs.Herd;

public class HerdUpdateDTO
{
    [Required(ErrorMessage = "Please provide a valid and meaningful name for the herd.")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "Please provide textual description of the herd.")]
    public required string Description { get; set; }

    public string? Rules { get; set; }

    public bool AllowNSFW { get; set; } = false;

    public List<int> FieldIds { get; set; } = [];

    [Image]
    [DataType(DataType.Upload)]
    public IFormFile? UploadedImage { get; set; }
}
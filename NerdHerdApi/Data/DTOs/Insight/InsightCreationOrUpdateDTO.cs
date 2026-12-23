using System.ComponentModel.DataAnnotations;
using NerdHerdApi.Validation;

namespace NerdHerdApi.Data.DTOs.Insight;

public class InsightCreationOrUpdateDTO
{
    [Required(ErrorMessage = "A valid title is required.")]
    public required string Title { get; set; }

    [DataType(DataType.Text)]
    public string? Text { get; set; }

    public bool IsNSFW { get; set; } = false;
    
    public List<int> TopicIds { get; set; } = [];

    [Image]
    [DataType(DataType.Upload)]
    public IFormFile? UploadedImage { get; set; }

}
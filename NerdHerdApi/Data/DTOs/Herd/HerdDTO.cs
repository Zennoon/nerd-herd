using System.Diagnostics.CodeAnalysis;
using NerdHerdApi.Data.DTOs.Field;
using NerdHerdApi.Settings;

namespace NerdHerdApi.Data.DTOs.Herd;

[method: SetsRequiredMembers]
public class HerdDTO(Models.Herd herd, DefaultImagesSettings imagesSettings)
{
    public int Id { get; set; } = herd.Id;
    public required DateTime CreatedAt { get; set; } = herd.CreatedAt;
    public required string Name { get; set; } = herd.Name;
    public required string Description { get; set; } = herd.Description;
    public required bool AllowNSFW { get; set; } = herd.AllowNSFW;
    public required string ImageUrl { get; set; } =
        herd.UploadedImageUrl ?? imagesSettings.GetHerdImageUrl(herd.AllowNSFW);
    public List<FieldDTO> Fields { get; set; } =
    [.. herd.HerdFields.Select(herdField => new FieldDTO(herdField.Field))];
}

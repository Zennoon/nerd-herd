using System.Net.Http.Headers;
using NerdHerdApi.Data.DTOs.Herd;

namespace NerdHerdApi.Data.DTOs.Moderation;


public class HerdNSFWDetectionRequestDTO(HerdCreationOrUpdateDTO dto)
{
    public string HerdText { get; set; } = $"{dto.Name} {dto.Description} {dto.Rules}";
    public IFormFile? HerdImage { get; set; } = dto.UploadedImage;

    public MultipartFormDataContent ToMultipartContent()
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent(HerdText), "herd_text" }
        };

        if (HerdImage is not null && !string.IsNullOrWhiteSpace(HerdImage.FileName))
        {
            var imageStream = HerdImage.OpenReadStream();
            var imageContent = new StreamContent(imageStream);
            imageContent.Headers.ContentType = new MediaTypeHeaderValue(HerdImage.ContentType ?? "application/octet-stream");

            form.Add(imageContent, "herd_image", HerdImage.FileName);
        }
        return form;
    }
}
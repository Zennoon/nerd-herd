using System.Net.Http.Headers;
using NerdHerdApi.Data.DTOs.Insight;

namespace NerdHerdApi.Data.DTOs.Moderation;

public class InsightNSFWDetectionRequestDTO(InsightCreationOrUpdateDTO dto)
{
    public string InsightText { get; set; } = $"{dto.Title} {dto.Text}";
    public IFormFile? InsightImage { get; set; } = dto.UploadedImage;

    public MultipartFormDataContent ToMultipartContent()
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent(InsightText), "insight_text" },
        };

        if (InsightImage is not null && !string.IsNullOrWhiteSpace(InsightImage.FileName))
        {
            var imageStream = InsightImage.OpenReadStream();
            var imageContent = new StreamContent(imageStream);
            imageContent.Headers.ContentType = new MediaTypeHeaderValue(
                InsightImage.ContentType ?? "application/octet-stream"
            );

            form.Add(imageContent, "insight_image", InsightImage.FileName);
        }
        return form;
    }
}

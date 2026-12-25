using NerdHerdApi.Data.DTOs.Herd;
using NerdHerdApi.Data.DTOs.Insight;
using NerdHerdApi.Data.DTOs.Moderation;
using NerdHerdApi.Data.DTOs.Note;
using NerdHerdApi.Services.Interfaces;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Implementations;

public class ModerationAPIService(HttpClient httpClient) : IModerationAPIService
{
    private readonly HttpClient _httpClient = httpClient;

    public async Task<Result<NSFWDetectionResponseDTO>> DetectHerdNSFW(HerdCreationOrUpdateDTO dto)
    {
        var form = new HerdNSFWDetectionRequestDTO(dto);

        var response = await _httpClient.PostAsync("/herds/detect_nsfw", form.ToMultipartContent());

        if (response.IsSuccessStatusCode)
        {
            var responseData = await response.Content.ReadFromJsonAsync<NSFWDetectionResponseDTO>();
            return Result<NSFWDetectionResponseDTO>.Ok(responseData!);
        }

        return Result<NSFWDetectionResponseDTO>.Fail(
            ErrorType.ServerError,
            await response.Content.ReadAsStringAsync()
        );
    }

    public async Task<Result<InsightHerdAlignmentResponseDTO>> CheckInsightHerdAlignment(
        InsightCreationOrUpdateDTO insightDTO,
        HerdDTO herdDTO,
        List<string> similarHerdsNames
    )
    {
        var form = new InsightHerdAlignmentRequestDTO(insightDTO, herdDTO, similarHerdsNames);

        var response = await _httpClient.PostAsync(
            "/insights/check_alignment",
            form.ToMultipartContent()
        );

        if (response.IsSuccessStatusCode)
        {
            var responseData =
                await response.Content.ReadFromJsonAsync<InsightHerdAlignmentResponseDTO>();
            return Result<InsightHerdAlignmentResponseDTO>.Ok(responseData!);
        }

        return Result<InsightHerdAlignmentResponseDTO>.Fail(
            ErrorType.ServerError,
            await response.Content.ReadAsStringAsync()
        );
    }

    public async Task<Result<NSFWDetectionResponseDTO>> DetectInsightNSFW(
        InsightCreationOrUpdateDTO dto
    )
    {
        var form = new InsightNSFWDetectionRequestDTO(dto);

        var response = await _httpClient.PostAsync(
            "/insights/detect_nsfw",
            form.ToMultipartContent()
        );

        if (response.IsSuccessStatusCode)
        {
            var responseData = await response.Content.ReadFromJsonAsync<NSFWDetectionResponseDTO>();
            return Result<NSFWDetectionResponseDTO>.Ok(responseData!);
        }

        return Result<NSFWDetectionResponseDTO>.Fail(
            ErrorType.ServerError,
            await response.Content.ReadAsStringAsync()
        );
    }

    public async Task<Result<NSFWDetectionResponseDTO>> DetectNoteNSFW(NoteCreationOrUpdateDTO dto)
    {
        var form = new NoteNSFWDetectionRequestDTO(dto);

        var response = await _httpClient.PostAsync(
            "/notes/detect_nsfw",
            form.ToMultipartContent()
        );

        if (response.IsSuccessStatusCode)
        {
            var responseData = await response.Content.ReadFromJsonAsync<NSFWDetectionResponseDTO>();
            return Result<NSFWDetectionResponseDTO>.Ok(responseData!);
        }

        return Result<NSFWDetectionResponseDTO>.Fail(
            ErrorType.ServerError,
            await response.Content.ReadAsStringAsync()
        );
    }
}

using NerdHerdApi.Data.DTOs.Herd;
using NerdHerdApi.Data.DTOs.Insight;
using NerdHerdApi.Data.DTOs.Moderation;
using NerdHerdApi.Data.DTOs.Note;
using NerdHerdApi.Models;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Interfaces;

public interface IModerationAPIService
{
    Task<Result<NSFWDetectionResponseDTO>> DetectHerdNSFW(HerdCreationOrUpdateDTO dto);
    Task<Result<NSFWDetectionResponseDTO>> DetectInsightNSFW(InsightCreationOrUpdateDTO dto);
    Task<Result<InsightHerdAlignmentResponseDTO>> CheckInsightHerdAlignment(InsightCreationOrUpdateDTO insightDTO, HerdDTO herdDTO, List<string> similarHerdsNames);
    Task<Result<NSFWDetectionResponseDTO>> DetectNoteNSFW(NoteCreationOrUpdateDTO dto);
}
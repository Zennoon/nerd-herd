using NerdHerdApi.Data.DTOs.Insight;
using NerdHerdApi.Data.DTOs.Moderation;
using NerdHerdApi.Data.DTOs.Response;
using NerdHerdApi.Models;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Interfaces;

public interface IInsightService
{
    // Read Services
    Task<Result<List<InsightDTO>>> GetMyInsightsAsync(string q = "", int page = 0, int pageSize = 0);
    Task<Result<List<InsightDTO>>> GetHerdInsightsAsync(int herdId, string q = "", SortEnum sort = SortEnum.Hot, int page = 1, int pageSize = 10);
    Task<Result<InsightDTO>> GetInsightByIdAsync(int id);

    // Create Services
    Task<Result<InsightHerdAlignmentResponseDTO>> CheckInsightHerdAlignmentAsync(int herdId, InsightCreationOrUpdateDTO dto);
    Task<Result<InsightDTO>> CreateInsightAsync(int herdId, InsightCreationOrUpdateDTO dto);

    // Update services
    Task<Result<InsightDTO>> UpdateInsightAsync(int insightId, InsightCreationOrUpdateDTO dto);

    // Delete services
    Task<Result<TimeStampedMessageDTO>> RemoveInsightAsync(int insightId);
}
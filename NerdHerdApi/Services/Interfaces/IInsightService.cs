using NerdHerdApi.Data.DTOs.Insight;
using NerdHerdApi.Data.DTOs.Moderation;
using NerdHerdApi.Models;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Interfaces;

public interface IInsightService
{
    // Read Services
    Task<Result<List<InsightDTO>>> GetHerdInsightsAsync(int herdId, string q = "", SortEnum sort = SortEnum.Hot, int page = 1, int pageSize = 10);
    Task<Result<InsightDTO>> GetInsightByIdAsync(int id);

    // Create Services
    Task<Result<InsightHerdAlignmentResponseDTO>> CheckInsightHerdAlignmentAsync(int herdId, InsightCreationOrUpdateDTO dto);
    Task<Result<InsightDTO>> CreateInsightAsync(int herdId, InsightCreationOrUpdateDTO dto);

    // Update services
    Task<Result<InsightDTO>> UpdateInsightAsync(int insightId, InsightCreationOrUpdateDTO dto);
}
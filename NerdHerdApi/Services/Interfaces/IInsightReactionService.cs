using NerdHerdApi.Data.DTOs.Insight;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Interfaces;

public interface IInsightReactionService
{
    Task<Result<InsightReactionDTO>> LikeInsightAsync(int insightId);
    Task<Result<InsightReactionDTO>> DislikeInsightAsync(int insightId);
}
using LinqKit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using NerdHerdApi.Data.DbContexts.Interfaces;
using NerdHerdApi.Data.DTOs.Herd;
using NerdHerdApi.Data.DTOs.Insight;
using NerdHerdApi.Data.DTOs.Moderation;
using NerdHerdApi.Data.DTOs.Response;
using NerdHerdApi.Models;
using NerdHerdApi.Services.Interfaces;
using NerdHerdApi.Settings;
using NerdHerdApi.Shared;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace NerdHerdApi.Services.Implementations;

public class InsightService(
    INerdHerdDbContextBase dbContext,
    ICurrentNerdService currentNerdService,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    IModerationAPIService moderationAPIService,
    IImageCDNService imageCDNService,
    DefaultImagesSettings imagesSettings
) : IInsightService
{
    private readonly INerdHerdDbContextBase _dbContext = dbContext;
    private readonly ICurrentNerdService _currentNerdService = currentNerdService;
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator =
        embeddingGenerator;

    private readonly IModerationAPIService _moderationAPIService = moderationAPIService;
    private readonly IImageCDNService _imageCDNService = imageCDNService;
    private readonly DefaultImagesSettings _imagesSettings = imagesSettings;

    public async Task<Result<InsightHerdAlignmentResponseDTO>> CheckInsightHerdAlignmentAsync(
        int herdId,
        InsightCreationOrUpdateDTO dto
    )
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<InsightHerdAlignmentResponseDTO>.Fail(
                nerdResult.ErrorType,
                nerdResult.Error ?? "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;

        var herdNerd = await _dbContext.HerdNerds.FindAsync(nerd.Id, herdId);
        if (herdNerd is null)
        {
            return Result<InsightHerdAlignmentResponseDTO>.Fail(
                ErrorType.Forbidden,
                "You must be a member of this herd to post insights."
            );
        }

        var similarHerdsNames = await _dbContext
            .Herds.Where(herd => herd.Id != herdNerd.HerdId && herd.Embedding != null)
            .OrderBy(herd => herd.Embedding!.CosineDistance(herdNerd.Herd.Embedding!))
            .Select(herd => herd.Name)
            .Take(5)
            .ToListAsync();

        var alignmentCheckResult = await _moderationAPIService.CheckInsightHerdAlignment(
            dto,
            new HerdDTO(herdNerd.Herd, _imagesSettings),
            similarHerdsNames
        );

        if (!alignmentCheckResult.Success)
        {
            return Result<InsightHerdAlignmentResponseDTO>.Fail(
                ErrorType.ServerError,
                $"An error was encountered while contacting the moderation service: {alignmentCheckResult.Error}"
            );
        }
        return Result<InsightHerdAlignmentResponseDTO>.Ok(alignmentCheckResult.Data);
    }

    public async Task<Result<InsightDTO>> CreateInsightAsync(
        int herdId,
        InsightCreationOrUpdateDTO dto
    )
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<InsightDTO>.Fail(
                nerdResult.ErrorType,
                nerdResult.Error ?? "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;

        var herdNerd = await _dbContext.HerdNerds.FindAsync(nerd.Id, herdId);
        if (herdNerd is null)
        {
            return Result<InsightDTO>.Fail(
                ErrorType.Forbidden,
                "You must be a member of this herd to post insights."
            );
        }

        var insight = new Insight
        {
            Title = dto.Title,
            Text = dto.Text,
            IsNSFW = dto.IsNSFW,
            HerdId = herdId,
            NerdId = nerd.Id,
        };

        var nsfwDetectionResult = await _moderationAPIService.DetectInsightNSFW(dto);
        if (!nsfwDetectionResult.Success)
        {
            return Result<InsightDTO>.Fail(
                ErrorType.ServerError,
                $"An error was encountered while contacting the moderation service: {nsfwDetectionResult.Error}"
            );
        }

        insight.IsAutoFlaggedNSFW = !nsfwDetectionResult.Data.OmniResult.IsFlagged;
        insight.NSFWConfidenceScore = nsfwDetectionResult.Data.OmniResult.Categories.First().Value;

        var nsfwDetectionInterpretation = InterpretNSFWDetectionResult(
            nsfwDetectionResult.Data,
            herdNerd.Herd.AllowNSFW
        );

        switch (nsfwDetectionInterpretation.ModerationStatus)
        {
            case ModerationStatusEnum.Accept:
                break;
            case ModerationStatusEnum.Manual:
                insight.Status = StatusEnum.PendingModeration;
                break;
            case ModerationStatusEnum.Reject:
                var message = "Either the provided text or image was found to violate our policy.";
                if (nsfwDetectionInterpretation.Labels.Count > 0)
                {
                    message +=
                        $" Found labels: {string.Join(", ", nsfwDetectionInterpretation.Labels)}";
                }
                return Result<InsightDTO>.Fail(ErrorType.BadRequest, message);
        }

        _dbContext.Insights.Add(insight);

        if (dto.UploadedImage is not null)
        {
            var uploadResult = await _imageCDNService.UploadInsightImageAsync(
                dto.UploadedImage,
                insight.Id
            );
            if (uploadResult.Success)
            {
                insight.UploadedImageUrl = uploadResult.Data;
            }
        }

        foreach (var topicId in dto.TopicIds)
        {
            var topic = await _dbContext.Topics.FindAsync(topicId);

            if (topic is not null)
            {
                _dbContext.InsightTopics.Add(
                    new InsightTopic() { InsightId = insight.Id, TopicId = topic.Id }
                );
            }
        }

        var embedding = await _embeddingGenerator.GenerateAsync(insight.ToEmbeddingText());
        insight.Embedding = new Vector(embedding.Vector);

        await _dbContext.SaveChangesAsync();
        return Result<InsightDTO>.Ok(new(insight, _imagesSettings));
    }

    public async Task<Result<List<InsightDTO>>> GetHerdInsightsAsync(
        int herdId,
        string q = "",
        SortEnum sort = SortEnum.Hot,
        int page = 1,
        int pageSize = 10
    )
    {
        var queryEmbedding = await _embeddingGenerator.GenerateAsync(q);
        var queryVector = new Vector(queryEmbedding.Vector);

        var insightQuery = _dbContext
            .Insights.AsExpandable()
            .Where(insight => insight.HerdId == herdId)
            .OrderBy(insight => insight.Embedding!.CosineDistance(queryVector));

        insightQuery = sort switch
        {
            SortEnum.Top => insightQuery.ThenByDescending(insight =>
                Insight.KudosCountExpr.Invoke(insight) - Insight.CritsCountExpr.Invoke(insight)
            ),
            SortEnum.Hot => insightQuery.ThenByDescending(insight =>
                Math.Log10(
                    Math.Max(
                        Math.Abs(
                            Insight.KudosCountExpr.Invoke(insight)
                                - Insight.CritsCountExpr.Invoke(insight)
                        ),
                        1
                    )
                )
                + (
                    (
                        Insight.KudosCountExpr.Invoke(insight)
                            - Insight.CritsCountExpr.Invoke(insight)
                        > 0
                            ? 1.0
                        : Insight.KudosCountExpr.Invoke(insight)
                            - Insight.CritsCountExpr.Invoke(insight)
                        < 0
                            ? -1.0
                        : 0.0
                    )
                    * (insight.CreatedAt - DateTime.MinValue).TotalSeconds
                    / 45000.0
                )
            ),
            SortEnum.New => insightQuery.ThenByDescending(insight => insight.CreatedAt),
            _ => insightQuery,
        };

        var matchingInsights = await insightQuery
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Result<List<InsightDTO>>.Ok([
            .. matchingInsights.Select(insight => new InsightDTO(insight, _imagesSettings)),
        ]);
    }

    public async Task<Result<InsightDTO>> GetInsightByIdAsync(int id)
    {
        var insight = await _dbContext.Insights.FindAsync(id);

        if (insight is null)
            return Result<InsightDTO>.Fail(
                ErrorType.NotFound,
                "No insight was found with the given ID."
            );

        return Result<InsightDTO>.Ok(new(insight, _imagesSettings));
    }

    public async Task<Result<List<InsightDTO>>> GetMyInsightsAsync(
        string q = "",
        int page = 0,
        int pageSize = 0
    )
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<List<InsightDTO>>.Fail(
                ErrorType.Unauthorized,
                "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;
        var queryEmbedding = await _embeddingGenerator.GenerateAsync(q);
        var queryVector = new Vector(queryEmbedding.Vector);
        var matchingInsights = await _dbContext
            .Insights.Where(insight => insight.NerdId == nerd.Id && insight.Embedding != null)
            .OrderBy(insight => insight.Embedding!.CosineDistance(queryVector))
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Result<List<InsightDTO>>.Ok([
            .. matchingInsights.Select(insight => new InsightDTO(insight, _imagesSettings)),
        ]);
    }

    public async Task<Result<TimeStampedMessageDTO>> RemoveInsightAsync(int insightId)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<TimeStampedMessageDTO>.Fail(
                nerdResult.ErrorType,
                nerdResult.Error ?? "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;

        var insight = await _dbContext.Insights.FindAsync(insightId);
        if (insight is null)
            return Result<TimeStampedMessageDTO>.Fail(
                ErrorType.NotFound,
                "No insight was found with the given ID."
            );

        if (insight.NerdId != nerd.Id)
            return Result<TimeStampedMessageDTO>.Fail(
                ErrorType.Forbidden,
                "You are not authorized to remove another person's insights."
            );

        insight.Status = StatusEnum.DeletedByNerd;
        await _dbContext.SaveChangesAsync();
        return Result<TimeStampedMessageDTO>.Ok(
            new() { Message = "Insight has been deleted successfully.", TimeStamp = DateTime.Now }
        );
    }

    public async Task<Result<InsightDTO>> UpdateInsightAsync(
        int insightId,
        InsightCreationOrUpdateDTO dto
    )
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<InsightDTO>.Fail(
                nerdResult.ErrorType,
                nerdResult.Error ?? "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;

        var insight = await _dbContext.Insights.FindAsync(insightId);
        if (insight is null)
            return Result<InsightDTO>.Fail(
                ErrorType.NotFound,
                "No insight was found with the given ID."
            );

        if (insight.NerdId != nerd.Id)
            return Result<InsightDTO>.Fail(
                ErrorType.Forbidden,
                "You are not authorized to modify another person's insights."
            );

        var nsfwDetectionResult = await _moderationAPIService.DetectInsightNSFW(dto);
        if (!nsfwDetectionResult.Success)
        {
            return Result<InsightDTO>.Fail(
                ErrorType.ServerError,
                $"An error was encountered while contacting  the moderation service: {nsfwDetectionResult.Error}"
            );
        }

        insight.IsAutoFlaggedNSFW = !nsfwDetectionResult.Data.OmniResult.IsFlagged;
        insight.NSFWConfidenceScore = nsfwDetectionResult.Data.OmniResult.Categories.First().Value;

        var nsfwDetectionInterpretation = InterpretNSFWDetectionResult(
            nsfwDetectionResult.Data,
            insight.Herd.AllowNSFW
        );

        switch (nsfwDetectionInterpretation.ModerationStatus)
        {
            case ModerationStatusEnum.Accept:
                break;
            case ModerationStatusEnum.Manual:
                insight.Status = StatusEnum.PendingModeration;
                break;
            case ModerationStatusEnum.Reject:
                var message = "Either the provided text or image was found to violate our policy.";
                if (nsfwDetectionInterpretation.Labels.Count > 0)
                {
                    message +=
                        $" Found labels: {string.Join(", ", nsfwDetectionInterpretation.Labels)}";
                }
                return Result<InsightDTO>.Fail(ErrorType.BadRequest, message);
        }

        insight.Title = dto.Title;
        insight.Text = dto.Text;

        if (dto.UploadedImage is not null)
        {
            var uploadResult = await _imageCDNService.UploadInsightImageAsync(
                dto.UploadedImage,
                insight.Id
            );
            if (uploadResult.Success)
            {
                insight.UploadedImageUrl = uploadResult.Data;
            }
        }

        var excludedInsightTopics = insight.InsightTopics.Where(insightTopic =>
            !dto.TopicIds.Contains(insightTopic.Topic.Id)
        );
        var includedTopics = dto.TopicIds.Where(topicId =>
            !insight.InsightTopics.Any(insightTopic => insightTopic.Topic.Id == topicId)
        );

        foreach (var insightTopic in excludedInsightTopics)
        {
            _dbContext.InsightTopics.Remove(insightTopic);
        }
        foreach (var topicId in includedTopics)
        {
            _dbContext.InsightTopics.Add(new() { InsightId = insight.Id, TopicId = topicId });
        }

        var embedding = await _embeddingGenerator.GenerateAsync(insight.ToEmbeddingText());
        insight.Embedding = new Vector(embedding.Vector);

        await _dbContext.SaveChangesAsync();
        return Result<InsightDTO>.Ok(new InsightDTO(insight, _imagesSettings));
    }

    private NSFWDetectionInterpretationDTO InterpretNSFWDetectionResult(
        NSFWDetectionResponseDTO dto,
        bool allowNSFW
    )
    {
        if (dto.OmniResult.IsFlagged)
        {
            if (allowNSFW)
            {
                if (dto.ClipResult is not null && dto.ClipResult.IsFlagged)
                {
                    return new()
                    {
                        ModerationStatus = ModerationStatusEnum.Reject,
                        Labels = [.. dto.OmniResult.Categories.Select(category => category.Key)],
                    };
                }
                if (dto.DetoxifyResult.IsFlagged)
                {
                    return new()
                    {
                        ModerationStatus = ModerationStatusEnum.Reject,
                        Labels =
                        [
                            .. dto.DetoxifyResult.Labels.Select(label => label[0].ToString()),
                        ],
                    };
                }
                return new()
                {
                    ModerationStatus = ModerationStatusEnum.Manual,
                    Labels = [.. dto.OmniResult.Categories.Select(category => category.Key)],
                };
            }
            return new()
            {
                ModerationStatus = ModerationStatusEnum.Reject,
                Labels = [.. dto.OmniResult.Categories.Select(category => category.Key)],
            };
        }
        return new() { ModerationStatus = ModerationStatusEnum.Accept };
    }
}

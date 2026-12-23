using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using NerdHerdApi.Data.DbContexts.Interfaces;
using NerdHerdApi.Data.DTOs.Herd;
using NerdHerdApi.Data.DTOs.Insight;
using NerdHerdApi.Data.DTOs.Moderation;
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
    private readonly DefaultImagesSettings _imagesSetting = imagesSettings;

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
            new HerdDTO(herdNerd.Herd, _imagesSetting),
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
                insight.Status = InsightStatusEnum.PendingModeration;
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
        return Result<InsightDTO>.Ok(new(insight, _imagesSetting));
    }

    public Task<Result<List<InsightDTO>>> GetHerdInsightsAsync(
        int herdId,
        string q = "",
        SortEnum sort = SortEnum.Hot,
        int page = 1,
        int pageSize = 10
    )
    {
        throw new NotImplementedException();
    }

    public Task<Result<InsightDTO>> GetInsightByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Result<InsightDTO>> UpdateInsightAsync(
        int insightId,
        InsightCreationOrUpdateDTO dto
    )
    {
        throw new NotImplementedException();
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
                if (dto.ClipResult.IsFlagged)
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

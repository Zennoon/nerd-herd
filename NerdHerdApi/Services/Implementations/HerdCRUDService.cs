using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using NerdHerdApi.Data.DbContexts.Interfaces;
using NerdHerdApi.Data.DTOs.Herd;
using NerdHerdApi.Data.DTOs.Moderation;
using NerdHerdApi.Models;
using NerdHerdApi.Services.Interfaces;
using NerdHerdApi.Settings;
using NerdHerdApi.Shared;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace NerdHerdApi.Services.Implementations;

public class HerdCRUDService(
    INerdHerdDbContextBase dbContext,
    ICurrentNerdService currentNerdService,
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
    IModerationAPIService moderationAPIService,
    IImageCDNService imageCDNService,
    DefaultImagesSettings imagesSettings
) : IHerdCRUDService
{
    private readonly INerdHerdDbContextBase _dbContext = dbContext;
    private readonly ICurrentNerdService _currentNerdService = currentNerdService;
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator =
        embeddingGenerator;
    private readonly IModerationAPIService _moderationAPIService = moderationAPIService;
    private readonly IImageCDNService _imageCDNService = imageCDNService;
    private readonly DefaultImagesSettings _imagesSettings = imagesSettings;

    public async Task<Result<HerdDTO>> CreateHerdAsync(HerdCreationOrUpdateDTO dto)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<HerdDTO>.Fail(ErrorType.Unauthorized, "Please login and try again.");
        }

        var nerd = nerdResult.Data;

        var nsfwDetectionResult = await _moderationAPIService.DetectHerdNSFW(dto);
        if (!nsfwDetectionResult.Success)
        {
            return Result<HerdDTO>.Fail(
                ErrorType.ServerError,
                $"An error was encountered while contacting the moderation service: {nsfwDetectionResult.Error}"
            );
        }

        var nsfwDetectionInterpretation = InterpretNSFWDetectionResult(nsfwDetectionResult.Data);

        if (nsfwDetectionInterpretation.ModerationStatus == ModerationStatusEnum.Reject)
        {
            var message = "Either the provided text or image was found to violate our policy.";
            if (nsfwDetectionInterpretation.Labels.Count > 0)
            {
                message +=
                    $" Found labels: {string.Join(", ", nsfwDetectionInterpretation.Labels)}";
            }
            return Result<HerdDTO>.Fail(ErrorType.BadRequest, message);
        }

        var existingHerd = await _dbContext
            .Herds.Where(herd => herd.Name == dto.Name)
            .FirstOrDefaultAsync();
        if (existingHerd is not null)
        {
            return Result<HerdDTO>.Fail(
                ErrorType.Conflict,
                $"A herd with the given name: {dto.Name} already exists."
            );
        }

        await using var tx = await _dbContext.Database.BeginTransactionAsync();
        var herd = (
            await _dbContext.Herds.AddAsync(
                new Models.Herd
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    Rules = dto.Rules,
                    AllowNSFW = dto.AllowNSFW,
                }
            )
        ).Entity;

        if (dto.UploadedImage is not null)
        {
            var uploadResult = await _imageCDNService.UploadHerdImageAsync(
                dto.UploadedImage,
                herd.Id
            );

            if (uploadResult.Success)
            {
                herd.UploadedImageUrl = uploadResult.Data;
            }
        }

        foreach (var fieldId in dto.FieldIds)
        {
            var field = await _dbContext.Fields.FindAsync(fieldId);

            if (field is not null)
            {
                _dbContext.HerdFields.Add(new HerdField() { HerdId = herd.Id, FieldId = field.Id });
            }
        }

        _dbContext.HerdNerds.Add(
            new HerdNerd()
            {
                NerdId = nerd.Id,
                HerdId = herd.Id,
                Role = RoleEnum.Moderator,
            }
        );

        var embedding = await _embeddingGenerator.GenerateAsync(herd.ToEmbeddingText());
        herd.Embedding = new Vector(embedding.Vector);

        await _dbContext.SaveChangesAsync();
        await tx.CommitAsync();
        return Result<HerdDTO>.Ok(new HerdDTO(herd, _imagesSettings));
    }

    public async Task<Result<HerdDTO>> GetHerdByIdAsync(int herdId)
    {
        var herd = await _dbContext.Herds.FindAsync(herdId);

        if (herd is null)
            return Result<HerdDTO>.Fail(ErrorType.NotFound, "No herd was found with the given ID.");

        return Result<HerdDTO>.Ok(new(herd, _imagesSettings));
    }

    public async Task<Result<HerdDTO>> GetHerdByNameAsync(string name)
    {
        var herd = await _dbContext.Herds.Where(herd => herd.Name == name).FirstOrDefaultAsync();

        if (herd is null)
            return Result<HerdDTO>.Fail(
                ErrorType.NotFound,
                "No herd was found with the given name."
            );

        return Result<HerdDTO>.Ok(new(herd, _imagesSettings));
    }

    public async Task<Result<string?>> GetHerdRules(int herdId)
    {
        var herd = await _dbContext.Herds.FindAsync(herdId);

        if (herd is null)
            return Result<string?>.Fail(ErrorType.NotFound, "No herd was found with the given ID.");

        return Result<string?>.Ok(herd.Rules);
    }

    public async Task<Result<List<HerdDTO>>> GetHerdsAsync(
        string q = "",
        int page = 1,
        int pageSize = 10
    )
    {
        var queryEmbedding = await _embeddingGenerator.GenerateAsync(q);
        var queryVector = new Vector(queryEmbedding.Vector);

        var closestHerds = await _dbContext
            .Herds.Where(herd => herd.Embedding != null)
            .OrderBy(herd => herd.Embedding!.CosineDistance(queryVector))
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Result<List<HerdDTO>>.Ok([
            .. closestHerds.Select(herd => new HerdDTO(herd, _imagesSettings)),
        ]);
    }

    public async Task<Result<List<HerdDTO>>> GetHerdsByFieldsAsync(
        List<int> fieldIds,
        int page = 1,
        int pageSize = 10
    )
    {
        var matchingHerds = await _dbContext
            .Herds.Where(herd =>
                fieldIds.All(fieldId =>
                    herd.HerdFields.Any(herdField => herdField.Field.Id == fieldId)
                )
            )
            .OrderBy(herd => herd.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Result<List<HerdDTO>>.Ok([
            .. matchingHerds.Select(herd => new HerdDTO(herd, _imagesSettings)),
        ]);
    }

    public async Task<Result<List<HerdNerdDTO>>> GetMyHerdsAsync(
        string q = "",
        int page = 0,
        int pageSize = 10
    )
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<List<HerdNerdDTO>>.Fail(
                ErrorType.Unauthorized,
                "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;
        var queryEmbedding = await _embeddingGenerator.GenerateAsync(q);
        var queryVector = new Vector(queryEmbedding.Vector);
        var herdNerds = await _dbContext
            .HerdNerds.Where(herdNerd =>
                herdNerd.NerdId == nerd.Id && herdNerd.Herd.Embedding != null
            )
            .OrderBy(herdNerd => herdNerd.Herd.Embedding!.CosineDistance(queryVector))
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Result<List<HerdNerdDTO>>.Ok([
            .. herdNerds.Select(herdNerd => new HerdNerdDTO(herdNerd, _imagesSettings)),
        ]);
    }

    public async Task<Result<HerdDTO>> UpdateHerdAsync(int id, HerdCreationOrUpdateDTO dto)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<HerdDTO>.Fail(ErrorType.Unauthorized, "Please login and try again.");
        }

        var nerd = nerdResult.Data;
        var nsfwDetectionResult = await _moderationAPIService.DetectHerdNSFW(dto);
        if (!nsfwDetectionResult.Success)
        {
            return Result<HerdDTO>.Fail(
                ErrorType.ServerError,
                $"An error was encountered while contacting the moderation service: {nsfwDetectionResult.Error}"
            );
        }

        var nsfwDetectionInterpretation = InterpretNSFWDetectionResult(nsfwDetectionResult.Data);

        if (nsfwDetectionInterpretation.ModerationStatus == ModerationStatusEnum.Reject)
        {
            var message = "Either the provided text or image was found to violate our policy.";
            if (nsfwDetectionInterpretation.Labels.Count > 0)
            {
                message +=
                    $" Found labels: {string.Join(", ", nsfwDetectionInterpretation.Labels)}";
            }
            return Result<HerdDTO>.Fail(ErrorType.BadRequest, message);
        }
        var herd = await _dbContext.Herds.FindAsync(id);
        if (herd is null)
        {
            return Result<HerdDTO>.Fail(ErrorType.NotFound, "No herd was found with the given id.");
        }

        var herdNerd = nerd.HerdNerds.FirstOrDefault(herdNerd =>
            herdNerd.HerdId == id && herdNerd.Role == RoleEnum.Moderator
        );
        if (herdNerd is null)
        {
            return Result<HerdDTO>.Fail(
                ErrorType.Forbidden,
                "You need to be a moderator of the herd to modify it."
            );
        }

        herd.Name = dto.Name;
        herd.Description = dto.Description;
        herd.Rules = dto.Rules;
        herd.AllowNSFW = dto.AllowNSFW;

        var excludedHerdFields = herd.HerdFields.Where(herdField =>
            !dto.FieldIds.Contains(herdField.Field.Id)
        );
        var includedFields = dto.FieldIds.Where(fieldId =>
            !herd.HerdFields.Any(herdField => herdField.Field.Id == fieldId)
        );

        foreach (var herdField in excludedHerdFields)
        {
            _dbContext.HerdFields.Remove(herdField);
        }
        foreach (var fieldId in includedFields)
        {
            _dbContext.HerdFields.Add(new() { HerdId = herd.Id, FieldId = fieldId });
        }

        if (dto.UploadedImage is not null)
        {
            await _imageCDNService.DeleteHerdImageAsync(herd.Id, herd.UploadedImageUrl);
            var uploadResult = await _imageCDNService.UploadHerdImageAsync(
                dto.UploadedImage,
                herd.Id
            );

            if (uploadResult.Success)
            {
                herd.UploadedImageUrl = uploadResult.Data;
            }
        }

        var embedding = await _embeddingGenerator.GenerateAsync(herd.ToEmbeddingText());
        herd.Embedding = new Vector(embedding.Vector);

        await _dbContext.SaveChangesAsync();
        return Result<HerdDTO>.Ok(new HerdDTO(herd, _imagesSettings));
    }

    private NSFWDetectionInterpretationDTO InterpretNSFWDetectionResult(
        NSFWDetectionResponseDTO dto
    )
    {
        if (dto.OmniResult.IsFlagged)
        {
            return new()
            {
                ModerationStatus = ModerationStatusEnum.Reject,
                Labels = dto.OmniResult.Categories.Select(category => category.Key).ToList(),
            };
        }
        return new() { ModerationStatus = ModerationStatusEnum.Accept };
    }
}

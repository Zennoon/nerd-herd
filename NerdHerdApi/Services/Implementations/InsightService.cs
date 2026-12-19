using NerdHerdApi.Data.DbContexts.Interfaces;
using NerdHerdApi.Data.DTOs.Insight;
using NerdHerdApi.Models;
using NerdHerdApi.Services.Interfaces;
using NerdHerdApi.Settings;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Implementations;

public class InsightService(INerdHerdDbContextBase dbContext, ICurrentNerdService currentNerdService, IImageCDNService imageCDNService, DefaultImagesSettings imagesSettings): IInsightService
{
    private readonly INerdHerdDbContextBase _dbContext = dbContext;
    private readonly ICurrentNerdService _currentNerdService = currentNerdService;
    private readonly IImageCDNService _imageCDNService = imageCDNService;
    private readonly DefaultImagesSettings _imagesSetting = imagesSettings;

    public async Task<Result<InsightDTO>> CreateInsightAsync(int herdId, InsightCreationDTO dto)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<InsightDTO>.Fail(nerdResult.ErrorType, nerdResult.Error ?? "Please login and try again.");
        }

        var nerd = nerdResult.Data;

        var herdNerd = await _dbContext.HerdNerds.FindAsync(nerd.Id, herdId);
        if (herdNerd is null)
        {
            return Result<InsightDTO>.Fail(ErrorType.Forbidden, "You must be a member of this herd to post insights.");
        }

        var insight = new Insight
        {
            Title = dto.Title,
            Text = dto.Text,
            IsNSFW = dto.IsNSFW
        };

        return Result<InsightDTO>.Ok(new(insight, _imagesSetting));
    }

    public Task<Result<List<InsightDTO>>> GetHerdInsightsAsync(int herdId, string q = "", SortEnum sort = SortEnum.Hot, int page = 1, int pageSize = 10)
    {
        throw new NotImplementedException();
    }

    public Task<Result<InsightDTO>> GetInsightByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<Result<InsightDTO>> UpdateInsightAsync(int insightId, InsightUpdateDTO dto)
    {
        throw new NotImplementedException();
    }
}
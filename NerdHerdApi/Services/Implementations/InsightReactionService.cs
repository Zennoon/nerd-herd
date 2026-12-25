using NerdHerdApi.Data.DbContexts.Interfaces;
using NerdHerdApi.Data.DTOs.Insight;
using NerdHerdApi.Models;
using NerdHerdApi.Services.Interfaces;
using NerdHerdApi.Settings;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Implementations;

public class InsightReactionService(INerdHerdDbContextBase dbContext, ICurrentNerdService currentNerdService, DefaultImagesSettings imagesSettings): IInsightReactionService
{
    private readonly INerdHerdDbContextBase _dbContext = dbContext;
    private readonly ICurrentNerdService _currentNerdService = currentNerdService;
    private readonly DefaultImagesSettings _imagesSettings = imagesSettings;

    public async Task<Result<InsightReactionDTO>> DislikeInsightAsync(int insightId)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<InsightReactionDTO>.Fail(
                nerdResult.ErrorType,
                nerdResult.Error ?? "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;

        var insight = await _dbContext.Insights.FindAsync(insightId);
        if (insight is null)
        {
            return Result<InsightReactionDTO>.Fail(
                ErrorType.NotFound,
                "No insight was found with the provided ID."
            );
        }

        var herdNerd = await _dbContext.HerdNerds.FindAsync(nerd.Id, insight.HerdId);
        if (herdNerd is null)
        {
            return Result<InsightReactionDTO>.Fail(
                ErrorType.Forbidden,
                "You must be a member of this herd to give a kudos or a crit to an insight."
            );
        }

        var reaction = await _dbContext.InsightReactions.FindAsync(nerd.Id, insight.Id);

        if (reaction is null)
        {
            reaction = new InsightReaction
            {
                Nerd = nerd,
                Insight = insight,
                Reaction = Reaction.Crit
            };
            _dbContext.InsightReactions.Add(reaction);
        }
        else if (reaction.Reaction == Reaction.Kudos)
        {
            reaction.Reaction = Reaction.Crit;
        }
        else
        {
            _dbContext.InsightReactions.Remove(reaction);
        }
        
        await _dbContext.SaveChangesAsync();
        return Result<InsightReactionDTO>.Ok(new(reaction, _imagesSettings));
    }

    public async Task<Result<InsightReactionDTO>> LikeInsightAsync(int insightId)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<InsightReactionDTO>.Fail(
                nerdResult.ErrorType,
                nerdResult.Error ?? "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;

        var insight = await _dbContext.Insights.FindAsync(insightId);
        if (insight is null)
        {
            return Result<InsightReactionDTO>.Fail(
                ErrorType.NotFound,
                "No insight was found with the provided ID."
            );
        }

        var herdNerd = await _dbContext.HerdNerds.FindAsync(nerd.Id, insight.HerdId);
        if (herdNerd is null)
        {
            return Result<InsightReactionDTO>.Fail(
                ErrorType.Forbidden,
                "You must be a member of this herd to give a kudos or a crit to an insight."
            );
        }

        var reaction = await _dbContext.InsightReactions.FindAsync(nerd.Id, insight.Id);

        if (reaction is null)
        {
            reaction = new InsightReaction
            {
                Nerd = nerd,
                Insight = insight,
                Reaction = Reaction.Kudos
            };
            _dbContext.InsightReactions.Add(reaction);
        }
        else if (reaction.Reaction == Reaction.Crit)
        {
            reaction.Reaction = Reaction.Kudos;
        }
        else
        {
            _dbContext.InsightReactions.Remove(reaction);
        }
        
        await _dbContext.SaveChangesAsync();
        return Result<InsightReactionDTO>.Ok(new(reaction, _imagesSettings));    
    }
}
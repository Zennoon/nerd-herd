using Microsoft.EntityFrameworkCore;
using NerdHerdApi.Data.DbContexts.Interfaces;
using NerdHerdApi.Data.DTOs.Ban;
using NerdHerdApi.Data.DTOs.Response;
using NerdHerdApi.Data.DTOs.Role;
using NerdHerdApi.Models;
using NerdHerdApi.Services.Interfaces;
using NerdHerdApi.Settings;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Implementations;

public class HerdModerationService(
    INerdHerdDbContextBase dbContext,
    ICurrentNerdService currentNerdService,
    DefaultImagesSettings imagesSettings
) : IHerdModerationService
{
    private readonly INerdHerdDbContextBase _dbContext = dbContext;
    private readonly ICurrentNerdService _currentNerdService = currentNerdService;
    private readonly DefaultImagesSettings _imagesSettings = imagesSettings;

    public async Task<Result<BanDTO>> BanNerdFromHerdAsync(
        string nerdId,
        int herdId,
        BanCreationDTO dto
    )
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<BanDTO>.Fail(
                nerdResult.ErrorType,
                nerdResult.Error ?? "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;
        var moderatorHerdNerd = await _dbContext.HerdNerds.FindAsync(nerd.Id, herdId);

        if (moderatorHerdNerd is null || moderatorHerdNerd.Role != RoleEnum.Moderator)
        {
            return Result<BanDTO>.Fail(
                ErrorType.Forbidden,
                $"You must be a moderator of {moderatorHerdNerd?.Herd.Name ?? herdId.ToString()} to ban members."
            );
        }

        var memberHerdNerd = await _dbContext.HerdNerds.FindAsync(nerdId, herdId);
        if (memberHerdNerd is null)
        {
            return Result<BanDTO>.Fail(
                ErrorType.NotFound,
                $"No membership of {moderatorHerdNerd.Herd.Name} was found for the nerd with the given ID."
            );
        }

        if (memberHerdNerd.Role != RoleEnum.Member)
        {
            return Result<BanDTO>.Fail(
                ErrorType.Forbidden,
                "You are not authorized to ban moderators of a herd."
            );
        }

        var ban = new Ban()
        {
            HerdNerd = memberHerdNerd,
            Reason = dto.Reason,
            BanDuration = dto.BanDuration,
        };

        _dbContext.Bans.Add(ban);
        await _dbContext.SaveChangesAsync();

        return Result<BanDTO>.Ok(new(ban, _imagesSettings));
    }

    public async Task<Result<RoleDemotionDTO>> DemoteNerdFromModeratorAsync(
        string nerdId,
        int herdId,
        RoleDemotionCreationDTO dto
    )
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<RoleDemotionDTO>.Fail(
                nerdResult.ErrorType,
                nerdResult.Error ?? "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;
        var moderatorHerdNerd = await _dbContext.HerdNerds.FindAsync(nerd.Id, herdId);

        if (moderatorHerdNerd is null || moderatorHerdNerd.Role != RoleEnum.Moderator)
        {
            return Result<RoleDemotionDTO>.Fail(
                ErrorType.Forbidden,
                $"You must be a moderator of {moderatorHerdNerd?.Herd.Name ?? herdId.ToString()} to demote moderators."
            );
        }

        var demotedHerdNerd = await _dbContext.HerdNerds.FindAsync(nerdId, herdId);
        if (demotedHerdNerd is null || demotedHerdNerd.Role != RoleEnum.Moderator)
        {
            return Result<RoleDemotionDTO>.Fail(
                ErrorType.NotFound,
                $"No moderator of {moderatorHerdNerd.Herd.Name} was found with the given ID."
            );
        }

        var existingDemotion = await _dbContext.RoleDemotions.FirstOrDefaultAsync(demotion =>
            demotion.HerdNerd == demotedHerdNerd
            && demotion.Moderator == nerd
            && !demotion.IsDisabled
        );
        if (existingDemotion is not null)
        {
            return Result<RoleDemotionDTO>.Fail(
                ErrorType.Conflict,
                "You have already demoted the given nerd."
            );
        }

        var demotion = new RoleDemotion
        {
            HerdNerd = demotedHerdNerd,
            Reason = dto.Reason,
            ModeratorId = moderatorHerdNerd.NerdId,
        };
        _dbContext.RoleDemotions.Add(demotion);
        await _dbContext.SaveChangesAsync();

        await ProcessDemotions(demotedHerdNerd);
        return Result<RoleDemotionDTO>.Ok(new(demotion, _imagesSettings));
    }

    public async Task<Result<RolePromotionDTO>> PromoteNerdToModeratorAsync(
        string nerdId,
        int herdId
    )
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<RolePromotionDTO>.Fail(
                nerdResult.ErrorType,
                nerdResult.Error ?? "Please login and try again."
            );
        }

        var nerd = nerdResult.Data;
        var moderatorHerdNerd = await _dbContext.HerdNerds.FindAsync(nerd.Id, herdId);

        if (moderatorHerdNerd is null || moderatorHerdNerd.Role != RoleEnum.Moderator)
        {
            return Result<RolePromotionDTO>.Fail(
                ErrorType.Forbidden,
                $"You must be a moderator of {moderatorHerdNerd?.Herd.Name ?? herdId.ToString()} to promote members."
            );
        }

        var promotedHerdNerd = await _dbContext.HerdNerds.FindAsync(nerdId, herdId);
        if (promotedHerdNerd is null || promotedHerdNerd.Role != RoleEnum.Member)
        {
            return Result<RolePromotionDTO>.Fail(
                ErrorType.NotFound,
                $"No member of {moderatorHerdNerd.Herd.Name} was found with the given ID."
            );
        }

        var existingPromotion = await _dbContext.RolePromotions.FirstOrDefaultAsync(promotion =>
            promotion.HerdNerd == promotedHerdNerd
            && promotion.Moderator == nerd
            && !promotion.IsDisabled
        );
        if (existingPromotion is not null)
        {
            return Result<RolePromotionDTO>.Fail(
                ErrorType.Conflict,
                "You have already demoted the given nerd."
            );
        }

        var promotion = new RolePromotion
        {
            HerdNerd = promotedHerdNerd,
            ModeratorId = moderatorHerdNerd.NerdId,
        };
        _dbContext.RolePromotions.Add(promotion);
        await _dbContext.SaveChangesAsync();

        await ProcessPromotions(promotedHerdNerd);
        return Result<RolePromotionDTO>.Ok(new(promotion, _imagesSettings));
    }

    public async Task<Result<TimeStampedMessageDTO>> ResignFromModerationAsync(int herdId)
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
        var herdNerd = await _dbContext.HerdNerds.FindAsync(nerd.Id, herdId);

        if (herdNerd is null || herdNerd.Role != RoleEnum.Moderator)
        {
            return Result<TimeStampedMessageDTO>.Fail(
                ErrorType.NotFound,
                "There was no moderator membership found for the herd with the given ID."
            );
        }

        herdNerd.Role = RoleEnum.Member;
        await _dbContext.SaveChangesAsync();
        return Result<TimeStampedMessageDTO>.Ok(
            new TimeStampedMessageDTO()
            {
                Message = $"You have resigned from moderating {herdNerd.Herd.Name} successfully.",
                TimeStamp = DateTime.Now,
            }
        );
    }

    public async Task<Result<TimeStampedMessageDTO>> UnbanNerdFromHerdAsync(
        string nerdId,
        int herdId
    )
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
        var moderatorHerdNerd = await _dbContext.HerdNerds.FindAsync(nerd.Id, herdId);
        if (moderatorHerdNerd is null || moderatorHerdNerd.Role != RoleEnum.Moderator)
        {
            return Result<TimeStampedMessageDTO>.Fail(
                ErrorType.Forbidden,
                $"You must be a moderator of {moderatorHerdNerd?.Herd.Name ?? herdId.ToString()} to unban members."
            );
        }

        var herdNerd = await _dbContext.HerdNerds.FindAsync(nerdId, herdId);
        if (herdNerd is null)
        {
            return Result<TimeStampedMessageDTO>.Fail(
                ErrorType.NotFound,
                "No membership of the nerd with the given ID was found in the herd with the given ID."
            );
        }

        foreach (var ban in herdNerd.Bans)
        {
            ban.IsDisabled = true;
        }

        await _dbContext.SaveChangesAsync();
        return Result<TimeStampedMessageDTO>.Ok(
            new TimeStampedMessageDTO
            {
                Message =
                    $"You have unbanned {herdNerd.Nerd.UserName} from {herdNerd.Herd.Name} successfully.",
            }
        );
    }

    private async Task<Result<TimeStampedMessageDTO>> ProcessPromotions(HerdNerd herdNerd)
    {
        var activeRolePromotionsCount = await _dbContext
            .RolePromotions.Where(rolePromotion =>
                rolePromotion.HerdNerd == herdNerd && rolePromotion.IsDisabled == false
            )
            .CountAsync();
        var herdModeratorsCount = await _dbContext
            .HerdNerds.Where(herdNerd =>
                herdNerd.HerdId == herdNerd.HerdId && herdNerd.Role == RoleEnum.Moderator
            )
            .CountAsync();

        if (activeRolePromotionsCount >= (herdModeratorsCount / 2))
        {
            herdNerd.Role = RoleEnum.Moderator;
            await DeactivatePromotionsAndDemotionsAsync(herdNerd);
        }

        return Result<TimeStampedMessageDTO>.Ok(
            new TimeStampedMessageDTO
            {
                Message = "Promotions have been processed successfully.",
                TimeStamp = DateTime.Now,
            }
        );
    }

    private async Task<Result<TimeStampedMessageDTO>> ProcessDemotions(HerdNerd herdNerd)
    {
        var activeRoleDemotionsCount = await _dbContext
            .RoleDemotions.Where(roleDemotion =>
                roleDemotion.HerdNerd == herdNerd && roleDemotion.IsDisabled == false
            )
            .CountAsync();
        var herdModeratorsCount = await _dbContext
            .HerdNerds.Where(herdNerd =>
                herdNerd.HerdId == herdNerd.HerdId && herdNerd.Role == RoleEnum.Moderator
            )
            .CountAsync();

        if (activeRoleDemotionsCount >= (herdModeratorsCount / 2))
        {
            herdNerd.Role = RoleEnum.Moderator;
            await DeactivatePromotionsAndDemotionsAsync(herdNerd);
        }

        return Result<TimeStampedMessageDTO>.Ok(
            new TimeStampedMessageDTO
            {
                Message = "Demotions have been processed successfully.",
                TimeStamp = DateTime.Now,
            }
        );
    }

    private async Task<Result<TimeStampedMessageDTO>> DeactivatePromotionsAndDemotionsAsync(
        HerdNerd herdNerd
    )
    {
        var rolePromotions = await _dbContext
            .RolePromotions.Where(rolePromotion => rolePromotion.HerdNerd == herdNerd)
            .ToListAsync();
        var roleDemotions = await _dbContext
            .RoleDemotions.Where(roleDemotion => roleDemotion.HerdNerd == herdNerd)
            .ToListAsync();

        foreach (var rolePromotion in rolePromotions)
        {
            rolePromotion.IsDisabled = true;
        }

        foreach (var roleDemotion in roleDemotions)
        {
            roleDemotion.IsDisabled = true;
        }

        await _dbContext.SaveChangesAsync();

        return Result<TimeStampedMessageDTO>.Ok(
            new TimeStampedMessageDTO
            {
                Message = "Promotions and demotions were deleted successfully.",
                TimeStamp = DateTime.Now,
            }
        );
    }
}

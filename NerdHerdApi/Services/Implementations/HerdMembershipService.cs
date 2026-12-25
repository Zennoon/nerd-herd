using System.Data.Entity;
using NerdHerdApi.Data.DbContexts.Interfaces;
using NerdHerdApi.Data.DTOs.Herd;
using NerdHerdApi.Data.DTOs.Response;
using NerdHerdApi.Models;
using NerdHerdApi.Settings;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Interfaces;

public class HerdMembershipService(
    INerdHerdDbContextBase dbContext,
    ICurrentNerdService currentNerdService,
    DefaultImagesSettings imagesSettings
) : IHerdMembershipService
{
    private readonly INerdHerdDbContextBase _dbContext = dbContext;
    private readonly ICurrentNerdService _currentNerdService = currentNerdService;
    private readonly DefaultImagesSettings _imagesSettings = imagesSettings;

    public async Task<Result<HerdNerdDTO>> JoinHerdAsync(int herdId)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<HerdNerdDTO>.Fail(
                nerdResult.ErrorType,
                nerdResult.Error ?? "Please login and try again."
            );
        }
        var nerd = nerdResult.Data;

        var herd = await _dbContext.Herds.FindAsync(herdId);
        if (herd is null)
        {
            return Result<HerdNerdDTO>.Fail(
                ErrorType.NotFound,
                "No herd was found with the given ID."
            );
        }

        var existingHerdNerd = await _dbContext.HerdNerds.FindAsync(nerd.Id, herd.Id);
        if (existingHerdNerd is not null)
        {
            return Result<HerdNerdDTO>.Fail(
                ErrorType.BadRequest,
                $"You are already a member of {herd.Name}."
            );
        }

        var herdNerd = new HerdNerd
        {
            NerdId = nerd.Id,
            HerdId = herd.Id,
            Role = RoleEnum.Member,
        };
        _dbContext.HerdNerds.Add(herdNerd);
        await _dbContext.SaveChangesAsync();

        return Result<HerdNerdDTO>.Ok(new(herdNerd, _imagesSettings));
    }

    public async Task<Result<TimeStampedMessageDTO>> LeaveHerdAsync(int herdId)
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
        if (herdNerd is null)
        {
            return Result<TimeStampedMessageDTO>.Fail(
                ErrorType.NotFound,
                "No membership was found for the given herd ID."
            );
        }

        _dbContext.HerdNerds.Remove(herdNerd);
        await _dbContext.SaveChangesAsync();

        var herdNerdCount = await _dbContext.HerdNerds.CountAsync(herdNerd =>
            herdNerd.HerdId == herdId
        );
        if (herdNerdCount <= 0)
        {
            _dbContext.Herds.Remove(herdNerd.Herd);
            await _dbContext.SaveChangesAsync();
        }
        return Result<TimeStampedMessageDTO>.Ok(
            new TimeStampedMessageDTO
            {
                Message = "Your membership to {herdNerd.Herd.Name} has been removed successfully.",
                TimeStamp = DateTime.Now,
            }
        );
    }
}

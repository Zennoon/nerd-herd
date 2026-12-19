using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NerdHerdApi.Data.DbContexts.Interfaces;
using NerdHerdApi.Data.DTOs.Nerd;
using NerdHerdApi.Data.DTOs.Response;
using NerdHerdApi.Models;
using NerdHerdApi.Services.Interfaces;
using NerdHerdApi.Settings;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Implementations;

public class NerdService(
    INerdHerdDbContextBase nerdHerdDbContextBase,
    UserManager<Nerd> userManager,
    ICurrentNerdService currentNerdService,
    IImageCDNService imageCDNService,
    DefaultImagesSettings imagesSettings
) : INerdService
{
    private readonly INerdHerdDbContextBase _dbContext = nerdHerdDbContextBase;
    private readonly UserManager<Nerd> _userManager = userManager;
    private readonly ICurrentNerdService _currentNerdService = currentNerdService;
    private readonly IImageCDNService _imageCDNService = imageCDNService;
    private readonly DefaultImagesSettings _imagesSettings = imagesSettings;

    public async Task<Result<TimeStampedMessageDTO>> DeleteNerdAccountAsync()
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<TimeStampedMessageDTO>.Fail(ErrorType.Unauthorized, "Please login and try again.");
        }

        var nerd = nerdResult.Data;
        var deleteImageResult = await _imageCDNService.DeleteNerdAvatarAsync(nerd.Id);
        var deleteResult = await _userManager.DeleteAsync(nerd);
        if (!deleteResult.Succeeded)
        {
            return Result<TimeStampedMessageDTO>.Fail(
                ErrorType.ServerError,
                string.Join("; ", deleteResult.Errors.Select(error => error.Description))
            );
        }

        return Result<TimeStampedMessageDTO>.Ok(
            new TimeStampedMessageDTO()
            {
                Message = "Account was deleted successfully!",
                TimeStamp = DateTime.UtcNow,
            }
        );
    }

    public async Task<Result<NerdDTO>> GetNerdProfileByClaimAsync()
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<NerdDTO>.Fail(ErrorType.Unauthorized, "Please login and try again.");
        }

        var nerd = nerdResult.Data;

        return Result<NerdDTO>.Ok(new(nerd, _imagesSettings));
    }

    public async Task<Result<NerdDTO>> GetNerdProfileByIdAsync(string nerdId)
    {
        var nerd = await _userManager.FindByIdAsync(nerdId);

        if (nerd is null)
        {
            return Result<NerdDTO>.Fail(ErrorType.NotFound, "No user was found with the given ID.");
        }
        return Result<NerdDTO>.Ok(new(nerd, _imagesSettings));
    }

    public async Task<Result<NerdDTO>> GetNerdProfileByUsernameAsync(string username)
    {
        var nerd = await _userManager.FindByNameAsync(username);

        if (nerd is null)
        {
            return Result<NerdDTO>.Fail(
                ErrorType.NotFound,
                "No user was found with the given username."
            );
        }
        return Result<NerdDTO>.Ok(new(nerd, _imagesSettings));
    }

    public async Task<Result<List<NerdDTO>>> SearchNerdByUsernameAsync(string query)
    {
        var matchingNerds = await _dbContext
            .Nerds.Where(nerd => nerd.UserName != null && nerd.UserName.StartsWith(query))
            .OrderBy(nerd => nerd.UserName)
            .Take(10)
            .ToListAsync();

        return Result<List<NerdDTO>>.Ok([
            .. matchingNerds.Select(nerd => new NerdDTO(nerd, _imagesSettings)),
        ]);
    }

    public async Task<Result<NerdDTO>> UpdateNerdProfileAsync(NerdUpdateDTO dto)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<NerdDTO>.Fail(ErrorType.Unauthorized, "Please login and try again.");
        }

        var nerd = nerdResult.Data;

        var existingNerd = await _userManager.FindByNameAsync(dto.Username);
        if (existingNerd is not null && existingNerd.Id != nerd.Id)
        {
            return Result<NerdDTO>.Fail(
                ErrorType.Conflict,
                "This username is taken. Please choose another username."
            );
        }

        nerd.UserName = dto.Username;
        nerd.Gender = dto.Gender;
        nerd.NSFWDisplay = dto.NSFWDisplay;
        nerd.DefaultAvatarName = dto.DefaultAvatarName;

        if (dto.UploadedAvatar is not null)
        {
            await _imageCDNService.DeleteNerdAvatarAsync(nerd.Id, nerd.UploadedAvatarUrl);
            var uploadResult = await _imageCDNService.UploadNerdAvatarAsync(
                dto.UploadedAvatar,
                nerd.Id
            );

            if (uploadResult.Success)
            {
                nerd.UploadedAvatarUrl = uploadResult.Data;
            }
        }

        await _userManager.UpdateAsync(nerd);
        return Result<NerdDTO>.Ok(new(nerd, _imagesSettings));
    }
}

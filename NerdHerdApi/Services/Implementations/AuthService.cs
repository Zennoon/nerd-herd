using System.Security.Claims;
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

public class AuthService(
    UserManager<Nerd> userManager,
    SignInManager<Nerd> signInManager,
    INerdHerdDbContextBase nerdHerdDbContextBase,
    ICurrentNerdService currentNerdService,
    IImageCDNService imageCDNService,
    DefaultImagesSettings imagesSettings
) : IAuthService
{
    private readonly UserManager<Nerd> _userManager = userManager;
    private readonly SignInManager<Nerd> _signInManager = signInManager;
    private readonly INerdHerdDbContextBase _dbContext = nerdHerdDbContextBase;
    private readonly ICurrentNerdService _currentNerdService = currentNerdService;
    private readonly IImageCDNService _imageCDNService = imageCDNService;
    private readonly DefaultImagesSettings _imagesSettings = imagesSettings;

    public async Task<Result<NerdDTO>> ChangeNerdEmailAsync(
        string userId,
        string email,
        string token
    )
    {
        var nerd = await _userManager.FindByIdAsync(userId);

        if (nerd is not null)
        {
            var result = await _userManager.ChangeEmailAsync(nerd, email, token);

            if (result.Succeeded)
            {
                nerd = await _userManager.FindByIdAsync(userId);

                if (nerd is not null)
                    return Result<NerdDTO>.Ok(new(nerd, _imagesSettings));
            }
            return Result<NerdDTO>.Fail(
                ErrorType.BadRequest,
                string.Join("; ", result.Errors.Select(error => error.Description))
            );
        }

        return Result<NerdDTO>.Fail(ErrorType.NotFound, "User not found.");
    }

    public async Task<Result<NerdDTO>> ConfirmNerdEmailAsync(string email, string token)
    {
        var nerd = await _userManager.FindByEmailAsync(email);
        if (nerd is null)
        {
            return Result<NerdDTO>.Fail(
                ErrorType.NotFound,
                "No user found with the provided credentials."
            );
        }

        var result = await _userManager.ConfirmEmailAsync(nerd, token);
        if (!result.Succeeded)
        {
            return Result<NerdDTO>.Fail(
                ErrorType.BadRequest,
                string.Join("; ", result.Errors.Select(error => error.Description))
            );
        }

        return Result<NerdDTO>.Ok(new NerdDTO(nerd, _imagesSettings));
    }

    public async Task<Result<NerdConfirmationTokenDTO>> GetChangeEmailTokenAsync(string newEmail)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<NerdConfirmationTokenDTO>.Fail(ErrorType.Unauthorized, "Please login and try again.");
        }

        var nerd = nerdResult.Data;
        if (newEmail == nerd.Email)
        {
            return Result<NerdConfirmationTokenDTO>.Fail(
                ErrorType.BadRequest,
                "The provided email is already set to your account."
            );
        }
        var existingNerd = await _userManager.FindByEmailAsync(newEmail);
        if (existingNerd is not null)
            return Result<NerdConfirmationTokenDTO>.Fail(
                ErrorType.Conflict,
                "Email is already in use."
            );

        var token = await _userManager.GenerateChangeEmailTokenAsync(nerd, newEmail);
        return Result<NerdConfirmationTokenDTO>.Ok(
            new NerdConfirmationTokenDTO { NerdDTO = new NerdDTO(nerd, _imagesSettings), Token = token }
        );
    }

    public async Task<Result<NerdConfirmationTokenDTO>> GetConfirmEmailTokenAsync(NerdLoginDTO dto)
    {
        var nerd = await _userManager.FindByEmailAsync(dto.Email);

        if (nerd is not null)
        {
            if (!nerd.EmailConfirmed)
            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(nerd);

                return Result<NerdConfirmationTokenDTO>.Ok(
                    new NerdConfirmationTokenDTO { NerdDTO = new NerdDTO(nerd, _imagesSettings), Token = token }
                );
            }

            return Result<NerdConfirmationTokenDTO>.Fail(
                ErrorType.Forbidden,
                "Your email has already been confirmed."
            );
        }

        return Result<NerdConfirmationTokenDTO>.Fail(ErrorType.NotFound, "User not found.");
    }

    public async Task<Result<NerdConfirmationTokenDTO>> GetPasswordResetTokenAsync(string email)
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<NerdConfirmationTokenDTO>.Fail(ErrorType.Unauthorized, "Please login and try again.");
        }

        var nerd = nerdResult.Data;

        var token = await _userManager.GeneratePasswordResetTokenAsync(nerd);
        return Result<NerdConfirmationTokenDTO>.Ok(
            new NerdConfirmationTokenDTO { NerdDTO = new NerdDTO(nerd, _imagesSettings), Token = token }
        );
    }

    public async Task<Result<NerdDTO>> LoginNerdAsync(NerdLoginDTO dto)
    {
        var nerd = await _userManager.FindByEmailAsync(dto.Email);

        if (nerd is not null)
        {
            var signInResult = await _signInManager.PasswordSignInAsync(
                nerd,
                dto.Password,
                true,
                false
            );

            if (!signInResult.Succeeded)
            {
                var isPasswordCorrect = await _userManager.CheckPasswordAsync(nerd, dto.Password);
                if (isPasswordCorrect)
                {
                    var isEmailVerified = await _userManager.IsEmailConfirmedAsync(nerd);

                    if (!isEmailVerified)
                        return Result<NerdDTO>.Fail(
                            ErrorType.Forbidden,
                            "Your email is not verified."
                        );
                }
                return Result<NerdDTO>.Fail(ErrorType.Unauthorized, "Invalid credentials.");
            }

            return Result<NerdDTO>.Ok(new NerdDTO(nerd, _imagesSettings));
        }
        return Result<NerdDTO>.Fail(ErrorType.Unauthorized, "Invalid credentials.");
    }

    public async Task<Result<TimeStampedMessageDTO>> LogoutNerdAsync()
    {
        var nerdResult = await _currentNerdService.GetCurrentNerdAsync();
        if (!nerdResult.Success)
        {
            return Result<TimeStampedMessageDTO>.Fail(ErrorType.Unauthorized, "Please login and try again.");
        }

        await _signInManager.SignOutAsync();
        return Result<TimeStampedMessageDTO>.Ok(
            new TimeStampedMessageDTO
            {
                Message = "You have logged out successfully.",
                TimeStamp = DateTime.UtcNow,
            }
        );
    }

    public async Task<Result<NerdConfirmationTokenDTO>> RegisterNerdAsync(NerdRegistrationDTO dto)
    {
        var userWithSameEmail = await _userManager.FindByEmailAsync(dto.Email);
        var userWithSameUsername = await _userManager.FindByNameAsync(dto.Username);

        if (userWithSameEmail is not null || userWithSameUsername is not null)
            return Result<NerdConfirmationTokenDTO>.Fail(
                ErrorType.Conflict,
                "A user with the given credentials already exists."
            );

        var nerd = new Nerd
        {
            Email = dto.Email,
            UserName = dto.Username,
            Gender = dto.Gender,
            NSFWDisplay = dto.NSFWDisplay,
            DefaultAvatarName = dto.DefaultAvatarName,
        };
        var result = await _userManager.CreateAsync(nerd, dto.Password);

        if (!result.Succeeded)
        {
            return Result<NerdConfirmationTokenDTO>.Fail(
                ErrorType.BadRequest,
                string.Join("; ", result.Errors.Select(error => error.Description))
            );
        }

        if (dto.UploadedAvatar is not null)
        {
            var uploadResult = await _imageCDNService.UploadNerdAvatarAsync(dto.UploadedAvatar, nerd.Id);

            if (uploadResult.Success)
            {
                nerd.UploadedAvatarUrl = uploadResult.Data;
                await _userManager.UpdateAsync(nerd);
            }
        }

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(nerd);
        return Result<NerdConfirmationTokenDTO>.Ok(
            new NerdConfirmationTokenDTO { NerdDTO = new NerdDTO(nerd, _imagesSettings), Token = token }
        );
    }

    public async Task<Result<TimeStampedMessageDTO>> ResetNerdPasswordAsync(
        string email,
        string token,
        string newPassword
    )
    {
        var nerd = await _userManager.FindByEmailAsync(email);

        if (nerd is null)
            return Result<TimeStampedMessageDTO>.Fail(
                ErrorType.NotFound,
                "No user found with the given credentials."
            );

        var result = await _userManager.ResetPasswordAsync(nerd, token, newPassword);
        if (!result.Succeeded)
        {
            return Result<TimeStampedMessageDTO>.Fail(
                ErrorType.BadRequest,
                string.Join("; ", result.Errors.Select(error => error.Description))
            );
        }

        return Result<TimeStampedMessageDTO>.Ok(
            new TimeStampedMessageDTO
            {
                Message = "Password has been reset successfully!",
                TimeStamp = DateTime.UtcNow,
            }
        );
    }
}

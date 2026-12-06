using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using NerdHerdApi.Data.DTOs.Nerd;
using NerdHerdApi.Data.DTOs.Response;
using NerdHerdApi.Models;
using NerdHerdApi.Services.Interfaces;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Implementations;

public class AuthService(
    UserManager<Nerd> userManager,
    SignInManager<Nerd> signInManager,
    ICurrentUserService currentUserService
) : IAuthService
{
    private readonly UserManager<Nerd> _userManager = userManager;
    private readonly SignInManager<Nerd> _signInManager = signInManager;
    private readonly ICurrentUserService _currentUserService = currentUserService;

    public async Task<Result<NerdDTO>> ChangeNerdEmailAsync(
        string userId,
        string email,
        string token
    )
    {
        throw new NotImplementedException();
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

        return Result<NerdDTO>.Ok(new NerdDTO(nerd));
    }

    public Task<Result<TimeStampedMessageDTO>> DeleteNerdAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Result<NerdConfirmationTokenDTO>> GetChangeEmailTokenAsync(
        ClaimsPrincipal user,
        string newEmail
    )
    {
        var currentNerdResult = _currentUserService.GetCurrentUser();

        if (!currentNerdResult.Success)
            return Result<NerdConfirmationTokenDTO>.Fail(
                currentNerdResult.ErrorType,
                currentNerdResult.Error ?? "Please make sure you are logged in and try again."
            );

        var nerd = await _userManager.GetUserAsync(currentNerdResult.Data);
        if (nerd is null)
            return Result<NerdConfirmationTokenDTO>.Fail(
                ErrorType.Forbidden,
                "You must be signed in."
            );

        var existingNerd = await _userManager.FindByEmailAsync(newEmail);
        if (existingNerd is not null)
            return Result<NerdConfirmationTokenDTO>.Fail(
                ErrorType.Conflict,
                "Email is already in use."
            );

        var token = await _userManager.GenerateChangeEmailTokenAsync(nerd, newEmail);
        return Result<NerdConfirmationTokenDTO>.Ok(
            new NerdConfirmationTokenDTO { NerdDTO = new NerdDTO(nerd), Token = token }
        );
    }

    public async Task<Result<NerdConfirmationTokenDTO>> GetPasswordResetTokenAsync(string email)
    {
        var currentNerdResult = _currentUserService.GetCurrentUser();

        if (!currentNerdResult.Success)
            return Result<NerdConfirmationTokenDTO>.Fail(
                currentNerdResult.ErrorType,
                currentNerdResult.Error ?? "Logout was unsuccessful."
            );

        var nerd = await _userManager.GetUserAsync(currentNerdResult.Data);
        if (nerd is null)
            return Result<NerdConfirmationTokenDTO>.Fail(
                ErrorType.Forbidden,
                "You must be signed in."
            );

        var token = await _userManager.GeneratePasswordResetTokenAsync(nerd);
        return Result<NerdConfirmationTokenDTO>.Ok(
            new NerdConfirmationTokenDTO { NerdDTO = new NerdDTO(nerd), Token = token }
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

            return Result<NerdDTO>.Ok(new NerdDTO(nerd));
        }
        return Result<NerdDTO>.Fail(ErrorType.Unauthorized, "Invalid credentials.");
    }

    public async Task<Result<TimeStampedMessageDTO>> LogoutNerdAsync()
    {
        var currentNerdResult = _currentUserService.GetCurrentUser();

        if (!currentNerdResult.Success)
            return Result<TimeStampedMessageDTO>.Fail(
                currentNerdResult.ErrorType,
                currentNerdResult.Error ?? "Logout was unsuccessful."
            );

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
        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser is not null)
            return Result<NerdConfirmationTokenDTO>.Fail(
                ErrorType.BadRequest,
                "A user with the given credentials already exists."
            );

        var nerd = new Nerd
        {
            Email = dto.Email,
            UserName = dto.Username,
            Gender = dto.Gender,
            NSFWDisplay = dto.NSFWDisplay,
        };
        var result = await _userManager.CreateAsync(nerd, dto.Password);

        if (!result.Succeeded)
        {
            return Result<NerdConfirmationTokenDTO>.Fail(
                ErrorType.BadRequest,
                string.Join("; ", result.Errors.Select(error => error.Description))
            );
        }

        var token = await _userManager.GenerateEmailConfirmationTokenAsync(nerd);
        return Result<NerdConfirmationTokenDTO>.Ok(
            new NerdConfirmationTokenDTO { NerdDTO = new NerdDTO(nerd), Token = token }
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

using System.Security.Claims;
using NerdHerdApi.Data.DTOs.Nerd;
using NerdHerdApi.Data.DTOs.Response;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Interfaces;

public interface IAuthService
{
    Task<Result<NerdConfirmationTokenDTO>> RegisterNerdAsync(NerdRegistrationDTO dto);
    Task<Result<NerdConfirmationTokenDTO>> GetConfirmEmailTokenAsync(NerdLoginDTO dto);
    Task<Result<NerdDTO>> ConfirmNerdEmailAsync(string email, string token);
    Task<Result<NerdDTO>> LoginNerdAsync(NerdLoginDTO dto);
    Task<Result<TimeStampedMessageDTO>> LogoutNerdAsync();
    Task<Result<NerdConfirmationTokenDTO>> GetPasswordResetTokenAsync(string email);
    Task<Result<TimeStampedMessageDTO>> ResetNerdPasswordAsync(string email, string token, string newPassword);
    Task<Result<NerdConfirmationTokenDTO>> GetChangeEmailTokenAsync(string newEmail);
    Task<Result<NerdDTO>> ChangeNerdEmailAsync(string userId, string email, string token);
}
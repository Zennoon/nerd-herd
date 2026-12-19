using NerdHerdApi.Data.DTOs.Nerd;
using NerdHerdApi.Data.DTOs.Response;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Interfaces;

public interface INerdService
{
    Task<Result<NerdDTO>> GetNerdProfileByClaimAsync();
    Task<Result<NerdDTO>> GetNerdProfileByIdAsync(string nerdId);
    Task<Result<NerdDTO>> GetNerdProfileByUsernameAsync(string username);
    Task<Result<List<NerdDTO>>> SearchNerdByUsernameAsync(string query);
    Task<Result<NerdDTO>> UpdateNerdProfileAsync(NerdUpdateDTO dto);
    Task<Result<TimeStampedMessageDTO>> DeleteNerdAccountAsync();
}
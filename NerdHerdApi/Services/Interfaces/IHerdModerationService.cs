using NerdHerdApi.Data.DTOs.Ban;
using NerdHerdApi.Data.DTOs.Response;
using NerdHerdApi.Data.DTOs.Role;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Interfaces;

public interface IHerdModerationService
{
    Task<Result<RolePromotionDTO>> PromoteNerdToModeratorAsync(string nerdId, int herdId);
    Task<Result<RoleDemotionDTO>> DemoteNerdFromModeratorAsync(string nerdId, int herdId, RoleDemotionCreationDTO dto);
    Task<Result<TimeStampedMessageDTO>> ResignFromModerationAsync(int herdId);
    Task<Result<BanDTO>> BanNerdFromHerdAsync(string nerdId, int herdId, BanCreationDTO dto);
    Task<Result<TimeStampedMessageDTO>> UnbanNerdFromHerdAsync(string nerdId, int herdId);
}
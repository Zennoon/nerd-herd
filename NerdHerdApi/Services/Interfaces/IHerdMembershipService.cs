using NerdHerdApi.Data.DTOs.Herd;
using NerdHerdApi.Data.DTOs.Response;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Interfaces;

public interface IHerdMembershipService
{
    Task<Result<HerdNerdDTO>> JoinHerdAsync(int herdId);
    Task<Result<TimeStampedMessageDTO>> LeaveHerdAsync(int herdId);
}
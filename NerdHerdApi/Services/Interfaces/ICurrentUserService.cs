using System.Security.Claims;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Interfaces;

public interface ICurrentUserService
{
    Result<ClaimsPrincipal> GetCurrentUser();
}

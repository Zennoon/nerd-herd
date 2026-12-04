using System.Security.Claims;
using NerdHerdApi.Models;
using NerdHerdApi.Services.Interfaces;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Implementations;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    public Result<ClaimsPrincipal> GetCurrentUser()
    {
        var nerd = _httpContextAccessor.HttpContext?.User;

        if (nerd is null || !nerd.Identity!.IsAuthenticated) return Result<ClaimsPrincipal>.Fail(ErrorType.NotFound, "No authenticated user found.");

        return Result<ClaimsPrincipal>.Ok(nerd);
    }
}
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using NerdHerdApi.Models;
using NerdHerdApi.Services.Interfaces;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Implementations;

// TODO: Change this to current nerd service and implement a function to extract the current nerd
public class CurrentNerdService(IHttpContextAccessor httpContextAccessor, UserManager<Nerd> userManager) : ICurrentNerdService
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly UserManager<Nerd> _userManager = userManager;

    public Result<ClaimsPrincipal> GetCurrentUser()
    {
        var currentUser = _httpContextAccessor.HttpContext?.User;

        if (currentUser is null)
            return Result<ClaimsPrincipal>.Fail(ErrorType.BadRequest, "No http context found.");
        if (currentUser.Identity!.IsAuthenticated)
            return Result<ClaimsPrincipal>.Fail(
                ErrorType.Unauthorized,
                "No authenticated user found."
            );

        return Result<ClaimsPrincipal>.Ok(currentUser);
    }

    public async Task<Result<Nerd>> GetCurrentNerdAsync()
    {
        var currentUserResult = GetCurrentUser();

        if (!currentUserResult.Success)
        {
            return Result<Nerd>.Fail(currentUserResult.ErrorType, currentUserResult.Error ?? "Could not retrieve current user");
        }

        var nerd = await _userManager.GetUserAsync(currentUserResult.Data);
        if (nerd is null)
        {
            return Result<Nerd>.Fail(ErrorType.NotFound, currentUserResult.Error ?? "Nerd could not be found from the current user.");
        }
        return Result<Nerd>.Ok(nerd);
    }
}

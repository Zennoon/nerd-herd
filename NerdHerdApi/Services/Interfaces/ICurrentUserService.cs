using System.Security.Claims;
using NerdHerdApi.Models;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Interfaces;

public interface ICurrentNerdService
{
    Result<ClaimsPrincipal> GetCurrentUser();
    Task<Result<Nerd>> GetCurrentNerdAsync();
}

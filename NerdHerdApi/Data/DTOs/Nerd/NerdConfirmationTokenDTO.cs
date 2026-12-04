using System.Diagnostics.CodeAnalysis;

namespace NerdHerdApi.Data.DTOs.Nerd;

public class NerdConfirmationTokenDTO(NerdDTO nerdDTO, string token)
{
    public required NerdDTO NerdDTO { get; set; } = nerdDTO;
    public required string Token { get; set; } = token;
}

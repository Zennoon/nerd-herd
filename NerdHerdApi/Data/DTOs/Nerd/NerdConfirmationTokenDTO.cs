using System.Diagnostics.CodeAnalysis;

namespace NerdHerdApi.Data.DTOs.Nerd;

public class NerdConfirmationTokenDTO
{
    public required NerdDTO NerdDTO { get; set; }
    public required string Token { get; set; }
}

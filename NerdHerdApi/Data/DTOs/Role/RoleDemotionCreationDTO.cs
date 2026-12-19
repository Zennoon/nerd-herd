using System.ComponentModel.DataAnnotations;

namespace NerdHerdApi.Data.DTOs.Role;

public class RoleDemotionCreationDTO
{
    [Required]
    public required string Reason { get; set; }
}
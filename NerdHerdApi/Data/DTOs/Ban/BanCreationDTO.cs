using System.ComponentModel.DataAnnotations;
using NerdHerdApi.Models;

namespace NerdHerdApi.Data.DTOs.Ban;

public class BanCreationDTO
{
    [Required]
    public required string Reason { get; set; }

    [Required]
    public TimeRangeEnum BanDuration { get; set; }
}
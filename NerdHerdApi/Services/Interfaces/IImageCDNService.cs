using NerdHerdApi.Data.DTOs.Response;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Interfaces;

public interface IImageCDNService
{
    Task<Result<string>> UploadNerdAvatarAsync(IFormFile image, string nerdId);
    Task<Result<TimeStampedMessageDTO>> DeleteNerdAvatarAsync(string nerdId, string? url = null);
    Task<Result<string>> UploadHerdImageAsync(IFormFile image, int herdId);
    Task<Result<TimeStampedMessageDTO>> DeleteHerdImageAsync(int herdId, string? url = null);
    Task<Result<string>> UploadInsightImageAsync(IFormFile image, int insightId);
    Task<Result<TimeStampedMessageDTO>> DeleteInsightImageAsync(int insightId, string? url = null);
}
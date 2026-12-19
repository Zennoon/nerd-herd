using System.Text.RegularExpressions;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using NerdHerdApi.Data.DTOs.Response;
using NerdHerdApi.Services.Interfaces;
using NerdHerdApi.Settings;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Implementations;

public class CloudinaryImageCDNService(CloudinarySettings cloudinarySettings) : IImageCDNService
{
    private readonly Cloudinary _cloudinary = new(
        new Account(
            cloudinarySettings.CloudName,
            cloudinarySettings.ApiKey,
            cloudinarySettings.ApiSecret
        )
    );

    public async Task<Result<TimeStampedMessageDTO>> DeleteHerdImageAsync(
        int herdId,
        string? url = null
    )
    {
        var publicId = $"herd-images/{herdId}";
        var deleteParams = new DeletionParams(publicId);
        var deleteResult = await _cloudinary.DestroyAsync(deleteParams);

        if (deleteResult.Error is not null)
        {
            if (url is not null)
            {
                publicId = ExtractPublicId(url);
                deleteParams.PublicId = publicId;
                deleteResult = await _cloudinary.DestroyAsync(deleteParams);
                if (deleteResult.Error is not null)
                {
                    return Result<TimeStampedMessageDTO>.Fail(
                        ErrorType.ServerError,
                        $"An error occurred while deleting image: {deleteResult.Error.Message}"
                    );
                }

                return Result<TimeStampedMessageDTO>.Ok(
                    new TimeStampedMessageDTO
                    {
                        TimeStamp = DateTime.UtcNow,
                        Message = "Image has been deleted successfully!",
                    }
                );
            }
            return Result<TimeStampedMessageDTO>.Fail(
                ErrorType.ServerError,
                $"An error occurred while deleting image: {deleteResult.Error.Message}"
            );
        }

        return Result<TimeStampedMessageDTO>.Ok(
            new TimeStampedMessageDTO
            {
                TimeStamp = DateTime.UtcNow,
                Message = "Image has been deleted successfully!",
            }
        );
    }

    public async Task<Result<TimeStampedMessageDTO>> DeleteInsightImageAsync(
        int insightId,
        string? url = null
    )
    {
        var publicId = $"insight-images/{insightId}";
        var deleteParams = new DeletionParams(publicId);
        var deleteResult = await _cloudinary.DestroyAsync(deleteParams);
        if (deleteResult.Error is not null)
        {
            if (url is not null)
            {
                publicId = ExtractPublicId(url);
                deleteParams.PublicId = publicId;
                deleteResult = await _cloudinary.DestroyAsync(deleteParams);
                if (deleteResult.Error is not null)
                {
                    return Result<TimeStampedMessageDTO>.Fail(
                        ErrorType.ServerError,
                        $"An error occurred while deleting image: {deleteResult.Error.Message}"
                    );
                }

                return Result<TimeStampedMessageDTO>.Ok(
                    new TimeStampedMessageDTO
                    {
                        TimeStamp = DateTime.UtcNow,
                        Message = "Image has been deleted successfully!",
                    }
                );
            }

            return Result<TimeStampedMessageDTO>.Fail(
                ErrorType.ServerError,
                $"An error occurred while deleting image: {deleteResult.Error.Message}"
            );
        }

        return Result<TimeStampedMessageDTO>.Ok(
            new TimeStampedMessageDTO
            {
                TimeStamp = DateTime.UtcNow,
                Message = "Image has been deleted successfully!",
            }
        );
    }

    public async Task<Result<TimeStampedMessageDTO>> DeleteNerdAvatarAsync(
        string nerdId,
        string? url = null
    )
    {
        var publicId = $"user-avatars/{nerdId}";
        var deleteParams = new DeletionParams(publicId);
        var deleteResult = await _cloudinary.DestroyAsync(deleteParams);
        if (deleteResult.Error is not null)
        {
            if (url is not null)
            {
                publicId = ExtractPublicId(url);
                deleteParams.PublicId = publicId;
                deleteResult = await _cloudinary.DestroyAsync(deleteParams);
                if (deleteResult.Error is not null)
                {
                    return Result<TimeStampedMessageDTO>.Fail(
                        ErrorType.ServerError,
                        $"An error occurred while deleting image: {deleteResult.Error.Message}"
                    );
                }

                return Result<TimeStampedMessageDTO>.Ok(
                    new TimeStampedMessageDTO
                    {
                        TimeStamp = DateTime.UtcNow,
                        Message = "Image has been deleted successfully!",
                    }
                );
            }
            return Result<TimeStampedMessageDTO>.Fail(
                ErrorType.ServerError,
                $"An error occurred while deleting image: {deleteResult.Error.Message}"
            );
        }

        return Result<TimeStampedMessageDTO>.Ok(
            new TimeStampedMessageDTO
            {
                TimeStamp = DateTime.UtcNow,
                Message = "Image has been deleted successfully!",
            }
        );
    }

    public string? ExtractPublicId(string url)
    {
        if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return null;
        }

        var regex = new Regex(
            @"/upload/(?:[^/]+/)*(?:v\d+/)?(?<path>.+?)(?:\.[^./?#]+)?(?:[?#].*)?$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase
        );
        var match = regex.Match(uri.AbsolutePath);

        if (!match.Success)
            return null;

        var publicId = match.Groups["path"].Value;
        return string.IsNullOrWhiteSpace(publicId) ? null : Uri.UnescapeDataString(publicId);
    }

    public async Task<Result<string>> UploadHerdImageAsync(IFormFile image, int herdId)
    {
        await using var ms = image.OpenReadStream();

        var uploadParams = new ImageUploadParams()
        {
            File = new FileDescription(image.FileName, ms),
            PublicId = $"herd-images/{herdId}",
            Overwrite = true,
            Transformation = new Transformation()
                .Width(512)
                .Height(512)
                .Crop("fill")
                .Quality("auto"),
        };

        var uploadResult = await _cloudinary.UploadAsync(uploadParams);
        if (uploadResult.Error is not null)
        {
            return Result<string>.Fail(
                ErrorType.ServerError,
                $"An error occurred while uploading image: {uploadResult.Error.Message}"
            );
        }

        return Result<string>.Ok(uploadResult.SecureUrl.ToString());
    }

    public async Task<Result<string>> UploadInsightImageAsync(IFormFile image, int insightId)
    {
        await using var ms = image.OpenReadStream();

        var uploadParams = new ImageUploadParams()
        {
            File = new FileDescription(image.FileName, ms),
            PublicId = $"insight-images/{insightId}",
            Overwrite = true,
        };

        var uploadResult = await _cloudinary.UploadAsync(uploadParams);
        if (uploadResult.Error is not null)
        {
            return Result<string>.Fail(
                ErrorType.ServerError,
                $"An error occurred while uploading image: {uploadResult.Error.Message}"
            );
        }

        return Result<string>.Ok(uploadResult.SecureUrl.ToString());
    }

    public async Task<Result<string>> UploadNerdAvatarAsync(IFormFile image, string nerdId)
    {
        await using var ms = image.OpenReadStream();

        var uploadParams = new ImageUploadParams()
        {
            File = new FileDescription(image.FileName, ms),
            PublicId = $"user-avatars/{nerdId}",
            Overwrite = true,
            Transformation = new Transformation()
                .Width(512)
                .Height(512)
                .Crop("fill")
                .Quality("auto"),
        };

        var uploadResult = await _cloudinary.UploadAsync(uploadParams);
        if (uploadResult.Error is not null)
        {
            return Result<string>.Fail(
                ErrorType.ServerError,
                $"An error occurred while uploading image: {uploadResult.Error.Message}"
            );
        }

        return Result<string>.Ok(uploadResult.SecureUrl.ToString());
    }
}

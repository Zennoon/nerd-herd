using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace NerdHerdApi.Services.Implementations;

public sealed class GlobalExceptionHandlerService(ILogger<GlobalExceptionHandlerService> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext _httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        logger.LogError(exception, $"Unhandled exception occurred: {exception.Message}");

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Server Error",
            Detail = exception.Message,
        };

        _httpContext.Response.StatusCode = problemDetails.Status.Value;
        await _httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}

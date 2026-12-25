using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using TaskManager.API.Common;

namespace TaskManager.API.Middleware;

public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        var (statusCode, response) = exception switch
        {
            ValidationException validationEx => (
                StatusCodes.Status400BadRequest,
                ApiResponse.Fail(
                    "Validation failed.",
                    validationEx.Errors.Select(e => e.ErrorMessage).ToList())),

            KeyNotFoundException notFoundEx => (
                StatusCodes.Status404NotFound,
                ApiResponse.Fail(notFoundEx.Message)),

            ArgumentException or InvalidOperationException domainEx => (
                StatusCodes.Status400BadRequest,
                ApiResponse.Fail(domainEx.Message)),

            _ => (
                StatusCodes.Status500InternalServerError,
                ApiResponse.Fail("An unexpected error occurred."))
        };

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}

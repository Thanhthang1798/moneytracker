using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace MoneyKeeper.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled request exception");
            await WriteProblemDetailsAsync(context, exception);
        }
    }

    private static Task WriteProblemDetailsAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail, extensions) = exception switch
        {
            ValidationException validationException => (
                StatusCodes.Status400BadRequest,
                "Validation failed",
                "One or more request fields are invalid.",
                new Dictionary<string, object?> { ["errors"] = validationException.Errors.Select(error => new { error.PropertyName, error.ErrorMessage }) }),
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Unauthorized", exception.Message, []),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Not found", exception.Message, []),
            InvalidOperationException => (StatusCodes.Status409Conflict, "Conflict", exception.Message, []),
            _ => (StatusCodes.Status500InternalServerError, "Server error", "An unexpected error occurred.", [])
        };

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        foreach (var extension in extensions)
        {
            problem.Extensions[extension.Key] = extension.Value;
        }

        context.Response.StatusCode = statusCode;
        return context.Response.WriteAsJsonAsync(problem);
    }
}

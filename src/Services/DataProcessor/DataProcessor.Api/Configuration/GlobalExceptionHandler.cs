using DataProcessor.Domain.Options;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace DataProcessor.Api.Configuration;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        IProblemDetailsService problemDetailsService,
        ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetailsService = problemDetailsService;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is OptionsException)
        {
            _logger.LogError(exception, "Application configuration error.");
        }
        else if (IsDatabaseFailure(exception) || IsMessagingFailure(exception))
        {
            _logger.LogError(exception, "External dependency failure during request handling.");
        }
        else
        {
            _logger.LogError(exception, "Unhandled exception during request handling.");
        }

        var (statusCode, problem) = CreateProblemDetails(httpContext, exception);

        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/problem+json";

        await _problemDetailsService.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem
        });

        return true;
    }

    private static (int StatusCode, ProblemDetails Problem) CreateProblemDetails(HttpContext httpContext, Exception exception)
    {
        if (exception is OptionsException options)
        {
            return (StatusCodes.Status500InternalServerError,
                new ProblemDetails
                {
                    Title = "Configuration error",
                    Detail = options.Message,
                    Status = StatusCodes.Status500InternalServerError,
                    Type = "https://httpstatuses.io/500",
                    Instance = httpContext.Request.Path
                });
        }

        if (IsDatabaseFailure(exception))
        {
            return (StatusCodes.Status503ServiceUnavailable,
                new ProblemDetails
                {
                    Title = "Database unavailable",
                    Detail = "Unable to access the meter readings database.",
                    Status = StatusCodes.Status503ServiceUnavailable,
                    Type = "https://httpstatuses.io/503",
                    Instance = httpContext.Request.Path
                });
        }

        if (IsMessagingFailure(exception))
        {
            return (StatusCodes.Status503ServiceUnavailable,
                new ProblemDetails
                {
                    Title = "Message broker unavailable",
                    Detail = "Unable to access RabbitMQ.",
                    Status = StatusCodes.Status503ServiceUnavailable,
                    Type = "https://httpstatuses.io/503",
                    Instance = httpContext.Request.Path
                });
        }

        return (StatusCodes.Status500InternalServerError,
            new ProblemDetails
            {
                Title = "An unexpected error occurred",
                Detail = exception.Message,
                Status = StatusCodes.Status500InternalServerError,
                Type = "https://httpstatuses.io/500",
                Instance = httpContext.Request.Path
            });
    }

    private static bool IsDatabaseFailure(Exception exception) =>
        IsExceptionFromNamespace(exception, "Npgsql")
        || IsExceptionFromNamespace(exception, "Microsoft.EntityFrameworkCore");

    private static bool IsMessagingFailure(Exception exception) =>
        IsExceptionFromNamespace(exception, "RabbitMQ.Client");

    private static bool IsExceptionFromNamespace(Exception exception, string namespacePrefix)
    {
        for (var current = exception; current is not null; current = current.InnerException)
        {
            var exceptionNamespace = current.GetType().Namespace;
            if (exceptionNamespace is not null
                && exceptionNamespace.StartsWith(namespacePrefix, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}

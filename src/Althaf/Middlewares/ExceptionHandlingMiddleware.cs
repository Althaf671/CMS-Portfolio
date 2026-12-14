/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Althaf.Web.SharedKernel.Abstractions;
using Althaf.Web.SharedKernel.Errors;
using Althaf.Web.SharedKernel.Extensions;

namespace Althaf.Web.Middlewares;

internal sealed class ExceptionHandlingMiddleware
{
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        ILogger<ExceptionHandlingMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _logger = logger;
        _environment = environment;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is ExceptionBase appException)
        {
            _logger.LogWarning(exception, "Handled application exception occured.");

            var error = Error.Create(
                appException.ErrorType,
                appException.GetType().Name,
                appException.Message,
                appException.Domain);

            var problemDetails = Result.Failure(error)
                .ToProblemDetailsObject(httpContext);

            httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
            httpContext.Response.ContentType = "application/problem+json";

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
        else
        {
            _logger.LogError(exception, "Unhandled exception occurred.");

            var error = _environment.IsDevelopment()
                ? SystemError.InternalServerError with { Description = exception.Message }
                : SystemError.InternalServerError;

            var problemDetails = Result.Failure(error)
                .ToProblemDetailsObject(httpContext);

            httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
            httpContext.Response.ContentType = "application/problem+json";

            await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

            return true;
        }
    }
}
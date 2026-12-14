/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


using System.Diagnostics;
using Althaf.Web.SharedKernel.Abstractions;
using Althaf.Web.SharedKernel.Errors;
using Microsoft.AspNetCore.Mvc;

namespace Althaf.Web.SharedKernel.Extensions;

public static class ResultExtension
{
    private const string ProblemTypeBaseUrl = "https://Barcelle/errors";

    public static IActionResult ToMessageResponse(string message, int status)
        => new ObjectResult(message) { StatusCode = status };

    public static ProblemDetails ToProblemDetailsObject(
        this Result result,
        HttpContext httpContext)
    {
        if (result.IsSuccess)
            throw new InvalidOperationException("Tidak bisa memanggil ToProblemDetails ketika result sukses.");

        var error = result.Error;
        var statusCode = error.ErrorType.MapToHttpStatusCode();

        return new ProblemDetails
        {
            Type = BuildProblemType(error),
            Title = error.Code.ToProblemTitle(),
            Status = statusCode,
            Detail = error.Description,
            Instance = httpContext.Request.Path,
            Extensions =
            {
                ["traceId"] = Activity.Current?.Id ?? httpContext.TraceIdentifier
            }
        };
    }

    public static IActionResult ToProblemDetails(
        this Result result,
        HttpContext httpContext)
    {
        var problemDetails = result.ToProblemDetailsObject(httpContext);
        return new ObjectResult(problemDetails) { StatusCode = problemDetails.Status };
    }

    private static string BuildProblemType(Error error)
    {
        var reason = error.Code.Contains('.')
            ? error.Code[(error.Code.IndexOf('.') + 1)..]
            : error.Code;

        var domainSegment = (error.Domain ?? "general").ToLowerInvariant();
        var reasonSegment = reason.ToKebabCase;

        return $"{ProblemTypeBaseUrl}/{domainSegment}/{reasonSegment}";
    }
}

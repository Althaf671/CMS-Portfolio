/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


using Althaf.Web.SharedKernel.Enums;

namespace Althaf.Web.SharedKernel.Extensions;

public static class ErrorExtension
{
    public static int MapToHttpStatusCode(this ErrorType type)
    {
        return type switch
        {
            ErrorType.BadRequest => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.ServiceUnavailable => StatusCodes.Status503ServiceUnavailable,
            ErrorType.TooManyRequests => StatusCodes.Status429TooManyRequests,
            ErrorType.Locked => StatusCodes.Status423Locked,
            ErrorType.RequestTimeout => StatusCodes.Status408RequestTimeout,
            _ => StatusCodes.Status500InternalServerError
        };
    }
}
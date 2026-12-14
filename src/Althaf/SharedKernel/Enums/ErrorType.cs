/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

namespace Althaf.Web.SharedKernel.Enums;

public enum ErrorType
{
    None,
    BadRequest,
    Unauthorized,
    Forbidden,
    Conflict,
    NotFound,
    ServiceUnavailable,
    TooManyRequests,
    RequestTimeout,
    InternalServerError,
    Locked
}
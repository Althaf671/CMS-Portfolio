/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using System.ComponentModel.DataAnnotations;

namespace Althaf.Web.Infrastructures.Identity.Options;

internal sealed class AuthenticationCookieOptions
{
    public const string SectionName = "AuthenticationCookie";

    [Required(ErrorMessage = "AuthenticationCookie:Name wajib diisi.")]
    public string Name { get; init; } = "__Auth";

    [Required(ErrorMessage = "AuthenticationCookie:LoginPath wajib diisi.")]
    public string LoginPath { get; init; } = "/identity/login";

    [Required(ErrorMessage = "AuthenticationCookie:LogoutPath wajib diisi.")]
    public string LogoutPath { get; init; } = "/identity/logout";

    [Required(ErrorMessage = "AuthenticationCookie:AccessDeniedPath wajib diisi.")]
    public string AccessDeniedPath { get; init; } = "/identity/access-denied";

    public int ExpireTimeSpanInHours { get; init; } = 8;
    public bool SlidingExpiration { get; init; } = true;
}
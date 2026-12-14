/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Microsoft.AspNetCore.Authorization;

namespace Althaf.Web.Infrastructures.Identity;

internal static class AppPolicies
{
    public const string SuperAdminOnly = nameof(SuperAdminOnly);

    public static void Configure(AuthorizationOptions options)
    {
        options.AddPolicy(SuperAdminOnly, p => p.RequireRole(AppRoles.SuperAdmin));
    }
}
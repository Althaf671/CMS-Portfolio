/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


using System.Security.Claims;
using Althaf.Web.Infrastructures.Identity;

namespace Althaf.Web.Extensions;

internal static class ClaimsPrincipalExtensions
{
    public static bool IsAdmin(this ClaimsPrincipal user) =>
        AppRoles.AllAdmin.Any(user.IsInRole);

    public static bool IsSuperAdmin(this ClaimsPrincipal user) =>
        user.IsInRole(AppRoles.SuperAdmin);

    public static bool HasPermissions(
        this ClaimsPrincipal user,
        string permission)
    {
        if (user.IsInRole(AppRoles.SuperAdmin))
            return true;

        return user.HasClaim(AppPermissions.ClaimType, permission);
    }
}
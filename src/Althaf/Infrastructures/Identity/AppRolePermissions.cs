/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

namespace Althaf.Web.Infrastructures.Identity;

internal static class AppRolePermissions
{
    private static readonly string[] Common =
    [
        AppPermissions.Dashboard.Read,
        AppPermissions.Setting.ReadMyProfile,
        AppPermissions.Setting.EditMyProfile,
        AppPermissions.Setting.ReadMyLoginAndSecurity,
        AppPermissions.Setting.EditMyLoginAndSecurity,
    ];

    private static string[] Module(string prefix) =>
        [.. Common, .. AppPermissions.All.Where(p => p.StartsWith(prefix + "."))];

    public static IReadOnlyDictionary<string, string[]> ByRole { get; } =
        new Dictionary<string, string[]>
        {
            [AppRoles.InquiriesAdmin] = Module("inquiries"),
            [AppRoles.BillingAdmin] = Module("billing"),
            [AppRoles.OfferingCategoriesAdmin] = Module("offering_categories"),
            [AppRoles.PortfoliosAdmin] = Module("portfolios"),
            [AppRoles.TicketingAdmin] = Module("ticketing"),
        };
}
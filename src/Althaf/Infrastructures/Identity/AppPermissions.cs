/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using System.Reflection;

namespace Althaf.Web.Infrastructures.Identity;

internal static class AppPermissions
{
    public const string ClaimType = "permission";

    public static class Dashboard
    {
        public const string Read = "dashboard.read";
        public const string Export = "dashboard.export";
    }

    public static class Billing
    {
        public const string ReadOverview = "billing.read_overview";
        public const string ReadDetail = "billing.read_detail";
        public const string Export = "billing.export";
    }

    public static class Setting
    {
        public const string ReadAllProfile = "setting.read_all_profile";
        public const string EditAllProfile = "setting.edit_all_profile";
        public const string ReadMyProfile = "setting.read_my_profile";
        public const string EditMyProfile = "setting.edit_my_profile";

        public const string ReadMyLoginAndSecurity = "setting.read_my_login_and_security";
        public const string EditMyLoginAndSecurity = "setting.edit_my_login_and_security";

        public const string EditGlobalNotification = "setting.edit_global_notification";

        public const string ReadLogActivity = "setting.read_log_activity";
        public const string ExportLogActivity = "setting.export_log_activity";
    }

    public static class Inquiries
    {
        public const string ReadOverview = "inquiries.read_overview";
        public const string ReadDetail = "inquiries.read_detail";
        public const string Create = "inquiries.create";
        public const string Edit = "inquiries.edit";
        public const string Export = "inquiries.export";
        public const string Delete = "inquiries.delete";
    }

    public static class Portfolios
    {
        public const string ReadOverview = "portfolios.read_overview";
        public const string ReadDetail = "portfolios.read_detail";
        public const string Create = "portfolios.create";
        public const string Edit = "portfolios.edit";
        public const string Export = "portfolios.export";
        public const string Delete = "portfolios.delete";
    }

    public static class OfferingCategories
    {
        public const string ReadOverview = "offering_categories.read_overview";
        public const string ReadDetail = "offering_categories.read_detail";
        public const string Create = "offering_categories.create";
        public const string Edit = "offering_categories.edit";
        public const string Export = "offering_categories.export";
        public const string Delete = "offering_categories.delete";
    }

    public static class Ticketing
    {
        public const string ReadOverview = "ticketing.read_overview";
        public const string ReadDetail = "ticketing.read_detail";
        public const string Create = "ticketing.create";
        public const string Edit = "ticketing.edit";
        public const string Export = "ticketing.export";
        public const string Delete = "ticketing.delete";
    }

    public static IReadOnlySet<string> All { get; } = typeof(AppPermissions)
        .GetNestedTypes(BindingFlags.Public)
        .SelectMany(t => t.GetFields(BindingFlags.Public | BindingFlags.Static))
        .Where(f => f.IsLiteral && f.FieldType == typeof(string))
        .Select(f => (string)f.GetRawConstantValue()!)
        .ToHashSet();
}
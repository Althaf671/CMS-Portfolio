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

public static class AppRoles
{
    public const string SuperAdmin = nameof(SuperAdmin);
    public const string InquiriesAdmin = nameof(InquiriesAdmin);
    public const string BillingAdmin = nameof(BillingAdmin);
    public const string OfferingCategoriesAdmin = nameof(OfferingCategoriesAdmin);
    public const string PortfoliosAdmin = nameof(PortfoliosAdmin);
    public const string TicketingAdmin = nameof(TicketingAdmin);

    public static readonly string[] AllAdmin =
    [
        SuperAdmin,
        InquiriesAdmin,
        BillingAdmin,
        OfferingCategoriesAdmin,
        PortfoliosAdmin,
        TicketingAdmin
    ];
}
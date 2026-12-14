/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


namespace Althaf.Web.Configurations;

internal sealed class FeatureManagementOptions
{
    public const string SectionName = "FeatureManagement";

    public bool TwoFactor { get; init; }
    public bool AccountSettings { get; init; }
    public bool ChangePassword { get; init; }
}
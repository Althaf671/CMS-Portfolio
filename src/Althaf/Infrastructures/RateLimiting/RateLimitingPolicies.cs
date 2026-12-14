/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


namespace Althaf.Web.Infrastructures.RateLimiting;

internal static class RateLimitingPolicies
{
    public const string LowRateAuth = nameof(LowRateAuth);
    public const string MediumRateAuth = nameof(MediumRateAuth);
    public const string HighRateAuth = nameof(HighRateAuth);

    public const string LowRateResource = nameof(LowRateResource);
    public const string MediumRateResource = nameof(MediumRateResource);
    public const string HighRateResource = nameof(HighRateResource);
}
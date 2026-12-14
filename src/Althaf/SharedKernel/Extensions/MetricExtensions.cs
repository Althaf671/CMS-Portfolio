/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


using System.Globalization;
using Althaf.Web.SharedKernel.Enums;
using Althaf.Web.SharedKernel.Helpers;
using Althaf.Web.SharedKernel.Models.Views;

namespace Althaf.Web.SharedKernel.Extensions;

public static class MetricExtension
{
    private static readonly CultureInfo Idn = CultureInfo.GetCultureInfo("id-ID");

    public static MetricTrend ToTrend(this MetricResponse metric) =>
        metric.TrendValue > 0 ? MetricTrend.Positive : MetricTrend.Nutral;

    public static string ToTrendText(this MetricResponse metric) =>
        metric.TrendValue.ToString("N0", Idn);

    public static string ToTrendRupiahText(this MetricResponse metric) =>
        NumberFormatter.RupiahCompact(metric.TrendValue);
}
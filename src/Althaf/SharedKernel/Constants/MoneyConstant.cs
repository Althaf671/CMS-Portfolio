/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

namespace Althaf.Web.SharedKernel.Constants;

internal static class MoneyConstant
{
    /// <summary>
    /// Minimum amount adalah IDR 100 (seratus)
    /// Maximum amoutn adalah IDR 1.000.000.000.000 (satu triliun)
    /// </summary>
    internal const decimal MinAmount = 100m;
    internal const decimal MaxAmount = 1_000_000_000_000m;
}
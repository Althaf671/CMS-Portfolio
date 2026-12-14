/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using System.Text.RegularExpressions;

namespace Althaf.Web.SharedKernel.Constants;

internal static partial class EmailConstant
{
    public const int MinEmailLength = 7;
    public const int MaxEmailLength = 254;
    public const int MaxLocalPartLength = 64;

    [GeneratedRegex(
        @"^[^@\s]+@([a-z0-9]([a-z0-9-]*[a-z0-9])?\.)+[a-z]{2,}$",
        RegexOptions.CultureInvariant,
        matchTimeoutMilliseconds: 250)]
    public static partial Regex EmailRegex();
}
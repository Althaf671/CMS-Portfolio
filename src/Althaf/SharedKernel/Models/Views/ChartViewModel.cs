/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

namespace Althaf.Web.SharedKernel.Models.Views;

public sealed record ChartViewModel
{
    public string Label { get; init; } = string.Empty;
    public int Value { get; init; }
}
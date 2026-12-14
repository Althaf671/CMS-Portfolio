/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


using System.ComponentModel.DataAnnotations;

namespace Althaf.Web.Configurations;

internal sealed class ApplicationOptions
{
    public const string SectionName = "App";

    [Required(ErrorMessage = "App:PublicBaseUrl wajib diisi.")]
    public string PublicBaseUrl { get; init; } = string.Empty;
}
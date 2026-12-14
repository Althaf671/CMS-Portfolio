/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

using Microsoft.AspNetCore.Identity;

internal sealed class ApplicationUser : IdentityUser
{
    public string? PreferredCulture { get; set; }
}
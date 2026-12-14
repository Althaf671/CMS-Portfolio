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

namespace Althaf.Web.Infrastructures.Identity.Options;

internal sealed class AdminAccountCredential
{
    [Required(ErrorMessage = "AdminCredentials:Username wajib diisi.")]
    public string Username { get; init; } = string.Empty;

    [Required(ErrorMessage = "AdminCredentials:Email wajib diisi.")]
    [EmailAddress(ErrorMessage = "AdminCredentials:Email tidak valid.")]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "AdminCredentials:Password wajib diisi.")]
    public string Password { get; init; } = string.Empty;

    [Required(ErrorMessage = "AdminCredentials:PhoneNumber wajib diisi.")]
    public string PhoneNumber { get; init; } = string.Empty;
}

internal sealed class AdminCredentialsOptions
{
    public const string SectionName = "AdminCredentials";

    [Required(ErrorMessage = "AdminCredentials:SuperAdmin wajib diisi.")]
    public AdminAccountCredential SuperAdmin { get; init; } = new();

    public IReadOnlyDictionary<string, AdminAccountCredential> ByRole =>
        new Dictionary<string, AdminAccountCredential>
        {
            [AppRoles.SuperAdmin] = SuperAdmin
        };
}

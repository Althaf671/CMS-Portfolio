/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */

namespace Althaf.Web.SharedKernel.Models.Auth;

public sealed record GetMyAccountResponse
{
    public string Id { get; init; } = string.Empty;
    public string UserName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public IList<string> Role { get; init; } = [];
    public bool IsEmailConfirmed { get; init; }
    public string Phone { get; init; } = string.Empty;
    public bool IsPhoneConfirmed { get; init; }
    public bool IsTwoFactorEnabled { get; init; }
}
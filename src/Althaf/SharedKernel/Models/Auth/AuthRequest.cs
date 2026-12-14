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
using Althaf.Web.SharedKernel.Constants;

namespace Althaf.Web.SharedKernel.Models.Auth;

public sealed record LoginRequest
{
    [Display(Name = "Alamat Email")]
    [Required(ErrorMessage = "Alamat email wajib diisi.")]
    [EmailAddress(ErrorMessage = "Format alamat email tidak valid.")]
    [MaxLength(EmailConstant.MaxEmailLength, ErrorMessage = "Alamat email terlalu panjang.")]
    public string Email { get; init; } = string.Empty;

    [Display(Name = "Kata Sandi")]
    [Required(ErrorMessage = "Kata sandi wajib diisi.")]
    [MaxLength(EntityConstant.MaxPasswordLength, ErrorMessage = "Kata sandi terlalu panjang.")]
    public string Password { get; init; } = string.Empty;

    [Display(Name = "Ingat Saya")]
    public bool RememberMe { get; init; }
}

public sealed record AuthenticatorSetupResponse(string SharedKey, string AuthenticatorUri);
public sealed record TwoFactorStatusResponse(bool HasAuthenticator, bool Is2faEnabled, int RecoveryCodesLeft);

public sealed record EnableAuthenticatorRequest(string Code);
public sealed record LoginWith2faRequest(string Code, bool RememberMe, bool RememberMachine);
public sealed record LoginWithRecoveryCodeRequest(string RecoveryCode);

public sealed record ChangePasswordRequest(string OldPassword, string NewPassword);
public sealed record SetPhoneNumberRequest(string? PhoneNumber);
public sealed record ConfirmEmailChangeRequest(string UserId, string Email, string Code);
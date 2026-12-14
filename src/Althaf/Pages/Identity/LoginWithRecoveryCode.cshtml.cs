/*
 * Althaf Mulya
 *
 * Copyright (c) 2026 Althaf671
 *
 * Commercial use are prohibited.
 *
 * You can modify or restribute but only for private projects.
 */


using AspNetCoreHero.ToastNotification.Abstractions;
using Althaf.Web.Extensions;
using Althaf.Web.Infrastructures.RateLimiting;
using Althaf.Web.SharedKernel.Extensions;
using Althaf.Web.SharedKernel.Interfaces;
using Althaf.Web.SharedKernel.Models.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.RateLimiting;

namespace Althaf.Web.Pages.Identity;

[AllowAnonymous]
[EnableRateLimiting(RateLimitingPolicies.HighRateAuth)]
public class LoginWithRecoveryCodeModel : PageModel
{
    private readonly IIdentityService _identityService;
    private readonly INotyfService _toast;

    public LoginWithRecoveryCodeModel(
        IIdentityService identityService,
        INotyfService toast)
    {
        _identityService = identityService;
        _toast = toast;
    }

    public sealed class InputModel
    {
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Kode pemulihan wajib diisi.")]
        public string RecoveryCode { get; set; } = string.Empty;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public IActionResult OnGet(string? returnUrl = null)
    {
        ReturnUrl = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : null;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : null;

        if (!ModelState.IsValid)
        {
            _toast.ToastError("Gagal Verifikasi", "Masukkan kode pemulihan yang valid.");
            return Page();
        }

        var result = await _identityService.LoginWithRecoveryCodeAsync(
            new LoginWithRecoveryCodeRequest(Input.RecoveryCode));
        if (result.IsFailure)
        {
            _toast.ToastError("Gagal Verifikasi", result.Error.Description!);
            ModelState.AddModelError(string.Empty, result.Error.Description!);
            return Page();
        }

        _toast.ToastInfo("Berhasil Masuk", result.Value!);

        if (!string.IsNullOrWhiteSpace(ReturnUrl))
            return LocalRedirect(ReturnUrl);

        return LocalRedirect(HttpContext.User.IsAdmin() ? "/admin/dashboard" : "/");
    }
}
